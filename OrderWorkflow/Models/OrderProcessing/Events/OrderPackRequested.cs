using OrderWorkflow.Models.OrderProcessing.Requests;

namespace OrderWorkflow.Models.OrderProcessing.Events
{
    public record OrderPackRequestedEvent(string WorkflowInstanceId, PackOrderRequest Request);
}
