using OrderWorkflow.Models.OrderProcessing.Shared;

namespace OrderWorkflow.Models.OrderProcessing.Requests
{
    public record OrderProcessingInput(
    Guid CustomerId,
    string CustomerName,
    WorkflowAddress ShippingAddress,
    WorkflowAddress? BillingAddress,
    IReadOnlyList<RequestedOrderItem> Items);
}
