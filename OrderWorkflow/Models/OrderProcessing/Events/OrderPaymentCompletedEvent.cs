namespace OrderWorkflow.Models.OrderProcessing.Events
{
    public record OrderPaymentCompletedEvent(
    string WorkflowInstanceId,
    Guid OrderId,
    string? TransactionId = null);
}
