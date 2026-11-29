using Dapr.Workflow;
using OrderWorkflow.Models.OrderProcessing.Requests;

namespace OrderWorkflow.Activities.OrderProcessingWorkflow
{
    public sealed class ReleaseStockActivity : WorkflowActivity<Guid, object?>
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<ReleaseStockActivity> _logger;

        public ReleaseStockActivity(IHttpClientFactory httpClientFactory, ILogger<ReleaseStockActivity> logger)
        {
            _httpClientFactory = httpClientFactory;
            _logger = logger;
        }

        public override async Task<object?> RunAsync(WorkflowActivityContext context, Guid reservationId)
        {
            var client = _httpClientFactory.CreateClient("warehouseservice");

            var releaseRequest = new ReleaseStockRequest(reservationId);
            var response = await client.PostAsJsonAsync("api/Stock/release", releaseRequest);

            response.EnsureSuccessStatusCode();

            _logger.LogInformation(
                "Released stock for reservation {ReservationId} in workflow {WorkflowInstanceId}",
                reservationId,
                context.InstanceId);

            return null;
        }
    }
}
