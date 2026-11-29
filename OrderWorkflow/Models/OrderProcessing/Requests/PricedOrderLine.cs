namespace OrderWorkflow.Models.OrderProcessing.Requests
{
    public record PricedOrderLine(
    Guid ProductId,
    string ProductName,
    decimal UnitPrice,
    int Quantity);
}
