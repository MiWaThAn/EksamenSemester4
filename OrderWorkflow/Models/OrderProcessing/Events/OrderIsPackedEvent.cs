namespace OrderWorkflow.Models.OrderProcessing.Events
{
    public sealed record OrderIsPackedEvent(string WorkflowInstanceId,Guid OrderId,string Status = "Packed");
}
