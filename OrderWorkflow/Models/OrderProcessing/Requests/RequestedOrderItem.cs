namespace OrderWorkflow.Models.OrderProcessing.Requests
{
    public record RequestedOrderItem(
    Guid ProductId,
    int Quantity);
}
