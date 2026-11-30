using Dapr.Client;
using Dapr.Workflow;
using OrderWorkflow.Models.OrderProcessing.Events;
using OrderWorkflow.Models.OrderProcessing.Requests;

namespace OrderWorkflow.Activities.OrderProcessingWorkflow
{
    public class RequestOrderPackingActivity : WorkflowActivity<PackOrderRequest, object?>
    {
        private readonly DaprClient _daprClient;
        private readonly ILogger<RequestOrderPackingActivity> _logger;

        public RequestOrderPackingActivity(DaprClient daprClient, ILogger<RequestOrderPackingActivity> logger)
        {
            _daprClient = daprClient;
            _logger = logger;
        }

        public override async Task<object?> RunAsync(WorkflowActivityContext context, PackOrderRequest request)
        {
            var message = new OrderPackRequestedEvent(context.InstanceId, request);

            await _daprClient.PublishEventAsync(pubsubName: "orderpubsub",topicName: "order-pack-request", data: message, cancellationToken: context.CancellationToken);

            _logger.LogInformation("Order-pack-request published for OrderId {OrderId} and workflow instance {InstanceId}", request.OrderId, context.InstanceId);

            return null;
        }
    }
}