using Dapr.Workflow;
using OrderWorkflow.Models.OrderProcessing.Requests;
using System.Net;

namespace OrderWorkflow.Activities.OrderProcessingWorkflow
{
    public class ReserveStockActivity : WorkflowActivity<ReserveStockRequest, object?>
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<ReserveStockActivity> _logger;

        public ReserveStockActivity(IHttpClientFactory httpClientFactory, ILogger<ReserveStockActivity> logger)
        {
            _httpClientFactory = httpClientFactory;
            _logger = logger;
        }

        public override async Task<object?> RunAsync(WorkflowActivityContext context, ReserveStockRequest request)
        {
            var client = _httpClientFactory.CreateClient("warehouseservice");

            var response = await client.PostAsJsonAsync("api/Stock/reserve", request);

            if (response.StatusCode == HttpStatusCode.Conflict)
            {
                var reason = await response.Content.ReadAsStringAsync();
                _logger.LogWarning(
                    "Stock reservation {ReservationId} failed due to insufficient stock or concurrency: {Reason}",
                    request.ReservationId,
                    reason);

                throw new InvalidOperationException(
                    $"Insufficient stock for reservation '{request.ReservationId}'.");
            }

            response.EnsureSuccessStatusCode();

            _logger.LogInformation(
                "Reserved stock for reservation {ReservationId} in workflow {WorkflowInstanceId}",
                request.ReservationId,
                context.InstanceId);

            return null;
        }
    }
}