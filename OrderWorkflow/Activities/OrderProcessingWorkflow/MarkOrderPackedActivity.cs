using Dapr.Client;
using Dapr.Workflow;
using OrderWorkflow.Models.OrderProcessing.Events;

namespace OrderWorkflow.Activities.OrderProcessingWorkflow
{
    public class MarkOrderPackedActivity : WorkflowActivity<Guid, object?>
    {
        private readonly DaprClient _daprClient;
        private readonly ILogger<MarkOrderPackedActivity> _logger;

        public MarkOrderPackedActivity(DaprClient daprClient, ILogger<MarkOrderPackedActivity> logger)
        {
            _daprClient = daprClient;
            _logger = logger;
        }

        public override async Task<object?> RunAsync(WorkflowActivityContext context, Guid orderId)
        {
            var packedEvent = new OrderPackedEvent(WorkflowInstanceId: context.InstanceId, OrderId: orderId);

            await _daprClient.PublishEventAsync(pubsubName: "orderpubsub",topicName: "order-packed", data: packedEvent);

            _logger.LogInformation("Order {OrderId} has been packed in workflow {WorkflowInstanceId}", orderId, context.InstanceId);

            return null;
        }
    }
}
