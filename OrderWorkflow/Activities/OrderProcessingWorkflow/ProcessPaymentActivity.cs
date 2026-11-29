using Dapr.Workflow;
using OrderWorkflow.Models.OrderProcessing.Requests;
using OrderWorkflow.Models.OrderProcessing.Results;

namespace OrderWorkflow.Activities.OrderProcessingWorkflow
{
    public class ProcessPaymentActivity : WorkflowActivity<PaymentRequest, PaymentResult>
    {
        private const decimal MaxAutoApprovedAmount = 1000m;
        private readonly ILogger<ProcessPaymentActivity> _logger;

        public ProcessPaymentActivity(ILogger<ProcessPaymentActivity> logger)
        {
            _logger = logger;
        }

        public override Task<PaymentResult> RunAsync(WorkflowActivityContext context, PaymentRequest request)
        {
            if (request.Amount <= 0)
            {
                _logger.LogWarning(
                    "Your payment has been rejected, as order {OrderId} has non positive amount of {Amount}",
                    request.OrderId,
                    request.Amount);

                return Task.FromResult(new PaymentResult(
                    Succeeded: false,
                    FailureReason: "Order total must be greater than zero."));
            }

            if (request.Amount > MaxAutoApprovedAmount)
            {
                _logger.LogInformation(
                    "Simulating declined payment for order {OrderId} with total {Amount} (Is higher than the limit {Limit})",
                    request.OrderId,
                    request.Amount,
                    MaxAutoApprovedAmount);

                return Task.FromResult(new PaymentResult(
                    Succeeded: false,
                    FailureReason: $"Insufficient funds for amount {request.Amount} (simulated limit: {MaxAutoApprovedAmount})."));
            }

            _logger.LogInformation(
                "Simulating approved payment for order {OrderId} with total {Amount}",
                request.OrderId,
                request.Amount);

            return Task.FromResult(new PaymentResult(
                Succeeded: true,
                FailureReason: null));
        }
    }
}
