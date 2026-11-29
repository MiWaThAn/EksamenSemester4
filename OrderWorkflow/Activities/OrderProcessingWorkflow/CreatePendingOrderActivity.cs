using Dapr.Client;
using Dapr.Workflow;
using Google.Protobuf;
using OrderWorkflow.Models.OrderProcessing.Requests;
using OrderWorkflow.Models.OrderProcessing.Results;

namespace OrderWorkflow.Activities.OrderProcessingWorkflow
{
    public class CreatePendingOrderActivity : WorkflowActivity<CreatePendingOrderRequest, object?>
    {
        private readonly DaprClient _daprClient;

        public CreatePendingOrderActivity(DaprClient daprClient)
        {
            _daprClient = daprClient;
        }

        public override async Task<object?> RunAsync(WorkflowActivityContext context, CreatePendingOrderRequest input)
        {
            var message = new
            {
                WorkflowInstanceId = context.InstanceId,
                Request = input
            };

            await _daprClient.PublishEventAsync("orderpubsub", "order-create-requested", message);
            return null;
        }
    }
}
