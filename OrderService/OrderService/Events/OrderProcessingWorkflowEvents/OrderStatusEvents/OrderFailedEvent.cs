namespace OrderService.Events.OrderProcessingWorkflowEvents.OrderStatusEvents
{
    public  record OrderFailedEvent(
    string WorkflowInstanceId,
    Guid OrderId,
    string? Reason = null);
}
