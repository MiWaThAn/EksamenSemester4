namespace OrderService.Events.OrderProcessingWorkflowEvents.OrderStatusEvents
{
    public record OrderPaymentCompletedEvent(
    string WorkflowInstanceId,
    Guid OrderId,
    string? TransactionId = null);
}
