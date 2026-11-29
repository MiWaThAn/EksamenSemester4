namespace OrderWorkflow.Models.OrderProcessing.Results
{
    public  record ProductSummaryDto(
    Guid Id,
    string Name,
    string? ImageUrl,
    decimal Price);
}
