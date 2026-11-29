using Dapr.Workflow;
using OrderWorkflow.Activities.OrderProcessingWorkflow;
using OrderWorkflow.Models.OrderProcessing.Events;
using OrderWorkflow.Models.OrderProcessing.Requests;
using OrderWorkflow.Models.OrderProcessing.Results;
namespace OrderWorkflow.Workflows
{
    public class OrderProcessingWorkflow : Workflow<OrderProcessingInput, OrderProcessingResult>
    {


        public override async Task <OrderProcessingResult> RunAsync(WorkflowContext context, OrderProcessingInput input)
        {
            
            var billingAddress = input.BillingAddress ?? input.ShippingAddress;
            var reservationId = context.NewGuid();
            Guid? orderId = null;
            try 
            {
                var productIds = input.Items.Select(i => i.ProductId).Distinct().ToList();

                var catalogProducts = await context.CallActivityAsync<IReadOnlyList<ProductSummaryDto>>(
                    nameof(GetProductsCatalogActivity),
                    productIds);

                var productMap = catalogProducts.ToDictionary(p => p.Id);

                var pricedLines = input.Items.Select(item =>
                {
                    if (!productMap.TryGetValue(item.ProductId, out var product))
                    {
                        throw new InvalidOperationException($"Product '{item.ProductId}' was not found in catalog.");
                    }

                    return new PricedOrderLine(
                        item.ProductId,
                        product.Name,
                        product.Price,
                        item.Quantity);
                }).ToList();


              

                await context.CallActivityAsync(
                nameof(ReserveStockActivity),
                new ReserveStockRequest(reservationId, input.Items));




                await context.CallActivityAsync(nameof(CreatePendingOrderActivity),new CreatePendingOrderRequest
                    (
                     input.CustomerId,
                     input.CustomerName,
                     input.ShippingAddress,
                     billingAddress,
                     pricedLines
                    ));

                var createdOrder = await context.WaitForExternalEventAsync<OrderCreatedEvent>
                    (
                    eventName: "OrderCreated",
                    timeout: TimeSpan.FromMinutes(5)
                    );

                orderId = createdOrder.OrderId;




                var payment = await context.CallActivityAsync<PaymentResult>(
                nameof(ProcessPaymentActivity),
                new PaymentRequest(orderId.Value, input.CustomerId, createdOrder.TotalPrice));

                if (!payment.Succeeded)
                {
                    await CompensateAsync(context, orderId, reservationId, markCancelled: false);
                    return new OrderProcessingResult(
                        orderId,
                        FinalStatus: "Failed",
                        IsSuccess: false,
                        FailureReason: payment.FailureReason ?? "Payment failed.");
                }


            }

            catch (Exception ex)
            {
                await CompensateAsync(context, orderId, reservationId, markCancelled: false);

                return new OrderProcessingResult(
                    orderId,
                    FinalStatus: "Failed",
                    IsSuccess: false,
                    FailureReason: ex.Message);
            }

            await context.CallActivityAsync(nameof(MarkOrderPaidActivity), orderId.Value);


            //MANGLER WAREHOUSESERVICE TIL REQUESTORDERPACKINGACTIVITY

                await context.CallActivityAsync(
                nameof(RequestOrderPackingActivity),
                new PackOrderRequest(orderId.Value, input.Items));

                await context.WaitForExternalEventAsync<string>(
                    eventName: "OrderPacked");



                await context.CallActivityAsync(nameof(MarkOrderPackedActivity), orderId.Value);





                await context.CallActivityAsync(nameof(MarkOrderCompletedActivity), orderId.Value);

                return new OrderProcessingResult(
                    orderId,
                    FinalStatus: "Completed",
                    IsSuccess: true);


           
            
            
        }

        private static async Task CompensateAsync(
            WorkflowContext context,
            Guid? orderId,
            Guid reservationId,
            bool markCancelled)
        {
            
            await context.CallActivityAsync(nameof(ReleaseStockActivity), reservationId);

            if (orderId is not null)
            {
                var activityName = markCancelled
                    ? nameof(MarkOrderCancelledActivity)
                    : nameof(MarkOrderFailedActivity);

                await context.CallActivityAsync(activityName, orderId.Value);
            }
        }

    }
}
