namespace OrderWorkflow.Models.OrderProcessing.Results
{
    public record OrderProcessingResult(
    Guid? OrderId,
    string FinalStatus,
    bool IsSuccess,
    string? FailureReason = null);
}
