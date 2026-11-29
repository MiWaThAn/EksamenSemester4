namespace OrderService.Events
{
    public record OrderCreateRequestedEvent(
    string WorkflowInstanceId,
    CreatePendingOrderPayload Request);

    public  record CreatePendingOrderPayload(
        Guid CustomerId,
        string CustomerName,
        AddressPayload ShippingAddress,
        AddressPayload BillingAddress,
        IReadOnlyList<OrderLinePayload> Lines);

    public record AddressPayload(
        string StreetNumber,
        string Street,
        string City,
        string ZipCode,
        string Country);

    public record OrderLinePayload(
        Guid ProductId,
        string ProductName,
        decimal UnitPrice,
        int Quantity);

    public record OrderCreatedEvent(
        string WorkflowInstanceId,
        Guid OrderId,
        decimal TotalPrice);
}
