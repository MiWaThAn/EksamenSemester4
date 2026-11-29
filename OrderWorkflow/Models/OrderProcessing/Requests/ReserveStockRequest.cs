namespace OrderWorkflow.Models.OrderProcessing.Requests
{
    public record ReserveStockRequest(
    Guid ReservationId,
    IReadOnlyList<RequestedOrderItem> Items);
}
