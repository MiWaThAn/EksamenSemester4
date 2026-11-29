namespace OrderWorkflow.Models.OrderProcessing.Results
{
    public record PaymentResult(
    bool Succeeded,
    string? TransactionId = null,
    string? FailureReason = null);
}
