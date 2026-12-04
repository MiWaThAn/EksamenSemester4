using OrderWorkflow.Models.OrderProcessing.Shared;

namespace OrderWorkflow.Models.OrderProcessing.Requests
{
    public record OrderProcessingInput(
        Guid CustomerId,
        string FirstName,
        string LastName,
        WorkflowAddress ShippingAddress,
        WorkflowAddress? BillingAddress)
    {
        public string CustomerName => $"{FirstName.Trim()} {LastName.Trim()}".Trim();
    }
}
