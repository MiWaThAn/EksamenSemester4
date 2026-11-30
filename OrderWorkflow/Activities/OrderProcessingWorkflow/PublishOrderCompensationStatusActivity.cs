using Dapr.Client;
using Dapr.Workflow;
using OrderWorkflow.Models.OrderProcessing.Events;
namespace OrderWorkflow.Activities.OrderProcessingWorkflow
{

    

    public class PublishOrderCompensationStatusActivity : WorkflowActivity<OrderStatusCompensationEvent, object?>
    {
        private readonly DaprClient _daprClient;
        private readonly ILogger<PublishOrderCompensationStatusActivity> _logger;

        public PublishOrderCompensationStatusActivity(DaprClient daprClient, ILogger<PublishOrderCompensationStatusActivity> logger)
        {
            _daprClient = daprClient;
            _logger = logger;
        }

        public override async Task<object?> RunAsync(WorkflowActivityContext context, OrderStatusCompensationEvent request)
        {
            var topicName = request.IsCancelled ? "order-cancelled" : "order-failed";

            await _daprClient.PublishEventAsync(
                pubsubName: "orderpubsub",
                topicName: topicName,
                data: request,
                cancellationToken: context.CancellationToken);

            _logger.LogInformation(
                "Published {TopicName} event for OrderId {OrderId} (InstanceId: {InstanceId})",
                topicName,
                request.OrderId,
                context.InstanceId);

            return null;
        }
    }
}