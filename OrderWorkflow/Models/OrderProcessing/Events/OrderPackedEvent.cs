namespace OrderWorkflow.Models.OrderProcessing.Events
{
    public record OrderPackedEvent(string WorkflowInstanceId,Guid OrderId);
}
