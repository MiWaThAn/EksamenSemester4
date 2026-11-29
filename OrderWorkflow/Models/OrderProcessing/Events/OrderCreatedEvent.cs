namespace OrderWorkflow.Models.OrderProcessing.Events
{
    public  record OrderCreatedEvent(
    string WorkflowInstanceId,
    Guid OrderId,
    decimal TotalPrice);
}
