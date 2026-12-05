using System.Text.Json.Serialization;

namespace OrderWorkflow.Activities.OrderProcessingWorkflow.GetCartActivity.Responses
{
    public record CartResponse(
    [property: JsonPropertyName("lines")] List<CartLineResponse>? Lines);
}
