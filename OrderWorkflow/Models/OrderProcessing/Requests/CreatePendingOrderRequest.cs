using OrderWorkflow.Models.OrderProcessing.Shared;

namespace OrderWorkflow.Models.OrderProcessing.Requests
{
    public record CreatePendingOrderRequest(
    Guid CustomerId,
    string CustomerName,
    WorkflowAddress ShippingAddress,
    WorkflowAddress BillingAddress,
    IReadOnlyList<PricedOrderLine> Lines);
}
