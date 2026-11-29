using Dapr.Client;
using Dapr.Workflow;
using OrderWorkflow.Models.OrderProcessing.Events;

namespace OrderWorkflow.Activities.OrderProcessingWorkflow
{
    public class MarkOrderPaidActivity : WorkflowActivity<Guid, object?>
    {
        private readonly DaprClient _daprClient;
        private readonly ILogger<MarkOrderPaidActivity> _logger;

        public MarkOrderPaidActivity(DaprClient daprClient, ILogger<MarkOrderPaidActivity> logger)
        {
            _daprClient = daprClient;
            _logger = logger;
        }

        public override async Task<object?> RunAsync(WorkflowActivityContext context, Guid orderId)
        {
            var paymentEvent = new OrderPaymentCompletedEvent(WorkflowInstanceId: context.InstanceId, OrderId: orderId);

            await _daprClient.PublishEventAsync(pubsubName: "orderpubsub", topicName: "order-paid", data: paymentEvent);

            _logger.LogInformation("Has published order-paid event forr order {OrderId} in workflow {WorkflowInstanceId}", orderId, context.InstanceId);

            return null;
        }
    }
}
