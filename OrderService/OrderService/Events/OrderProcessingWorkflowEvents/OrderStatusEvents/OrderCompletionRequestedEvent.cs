namespace OrderService.Events.OrderProcessingWorkflowEvents.OrderStatusEvents
{
    public record OrderCompletionRequestedEvent(
    string WorkflowInstanceId,
    Guid OrderId);
}
