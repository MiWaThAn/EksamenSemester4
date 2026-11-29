namespace OrderService.Events.OrderProcessingWorkflowEvents.OrderStatusEvents
{
    public record OrderPackingCompletedEvent(
     string WorkflowInstanceId,
     Guid OrderId);
}
