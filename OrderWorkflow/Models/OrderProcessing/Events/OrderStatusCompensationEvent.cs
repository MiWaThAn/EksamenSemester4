namespace OrderWorkflow.Models.OrderProcessing.Events
{
    public record OrderStatusCompensationEvent(
        string WorkflowInstanceId,
        Guid OrderId,
        bool IsCancelled,
        string? Reason = null);
}
