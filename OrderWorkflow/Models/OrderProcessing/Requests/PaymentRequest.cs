namespace OrderWorkflow.Models.OrderProcessing.Requests
{
    public record PaymentRequest(
    Guid OrderId,
    Guid CustomerId,
    decimal Amount);
}
