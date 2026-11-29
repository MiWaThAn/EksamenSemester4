namespace OrderWorkflow.Models.OrderProcessing.Requests
{
    public record PackOrderRequest(
    Guid OrderId,
    IReadOnlyList<RequestedOrderItem> Items);
}
