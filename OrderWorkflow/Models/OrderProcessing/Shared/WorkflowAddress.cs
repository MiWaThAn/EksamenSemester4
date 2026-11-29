namespace OrderWorkflow.Models.OrderProcessing.Shared
{
    public record WorkflowAddress(
    string StreetNumber,
    string Street,
    string City,
    string ZipCode,
    string Country);
}
