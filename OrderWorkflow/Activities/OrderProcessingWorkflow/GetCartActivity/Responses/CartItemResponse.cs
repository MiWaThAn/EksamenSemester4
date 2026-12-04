using System.Text.Json.Serialization;

namespace OrderWorkflow.Activities.OrderProcessingWorkflow.GetCartActivity.Responses
{

    public record CartLineResponse(
    [property: JsonPropertyName("productId")] Guid ProductId,
    [property: JsonPropertyName("quantity")] int Quantity);
}
