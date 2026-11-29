namespace OrderWorkflow.Models.OrderProcessing.Requests
{
    public record GetBatchProductsByIdsRequest(IReadOnlyList<Guid> Ids);
}
