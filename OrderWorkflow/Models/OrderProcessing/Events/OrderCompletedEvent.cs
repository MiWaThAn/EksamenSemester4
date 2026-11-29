namespace OrderWorkflow.Models.OrderProcessing.Events
{
    public record OrderCompletedEvent(string WorkflowInstanceId, Guid OrderId);
}
