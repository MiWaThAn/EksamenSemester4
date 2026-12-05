using Dapr.Client;
using Dapr.Workflow;
using OrderWorkflow.Activities.OrderProcessingWorkflow.GetCartActivity.Responses;
using OrderWorkflow.Models.OrderProcessing.Requests;


namespace OrderWorkflow.Activities.OrderProcessingWorkflow.GetCartActivity
{
    public class GetCartActivity : WorkflowActivity<Guid, IReadOnlyList<RequestedOrderItem>>
    {


        public GetCartActivity()
        {

        }

        public override async Task<IReadOnlyList<RequestedOrderItem>> RunAsync(WorkflowActivityContext context, Guid customerId)
        {

            using var httpClient = DaprClient.CreateInvokeHttpClient("shoppingcartservice");
            using var response = await httpClient.GetAsync($"api/internalcart?customerId={customerId}");

            response.EnsureSuccessStatusCode();
            var cart = await response.Content.ReadFromJsonAsync<CartResponse>();

            if (cart?.Lines is null || cart.Lines.Count == 0)
            {
                return [];
            }

            return cart.Lines
                .Select(l => new RequestedOrderItem(l.ProductId, l.Quantity))
                .ToList();
        }
    }
}
