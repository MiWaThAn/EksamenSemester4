using Dapr.Client;
using Dapr.Workflow;
using OrderWorkflow.Models.OrderProcessing.Events;

namespace OrderWorkflow.Activities.OrderProcessingWorkflow
{
    public class MarkOrderCompletedActivity : WorkflowActivity<Guid, object?>
    {
        private readonly DaprClient _daprClient;
        private readonly ILogger<MarkOrderCompletedActivity> _logger;

        public MarkOrderCompletedActivity(DaprClient daprClient, ILogger<MarkOrderCompletedActivity> logger)
        {
            _daprClient = daprClient;
            _logger = logger;
        }

        public override async Task<object?> RunAsync(WorkflowActivityContext context, Guid orderId)
        {
            var orderCompletedEvent = new OrderCompletedEvent(WorkflowInstanceId: context.InstanceId, OrderId: orderId);

            await _daprClient.PublishEventAsync(pubsubName: "orderpubsub", topicName: "order-completed", data: orderCompletedEvent);

            _logger.LogInformation("Order {OrderId} order-completed event sent in workflow {WorkflowInstanceId}", orderId, context.InstanceId);

            return null;
        }
    }
}
