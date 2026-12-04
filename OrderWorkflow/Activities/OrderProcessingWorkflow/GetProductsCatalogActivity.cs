using Dapr.Client;
using Dapr.Workflow;
using OrderWorkflow.Models.OrderProcessing.Requests;
using OrderWorkflow.Models.OrderProcessing.Results;

namespace OrderWorkflow.Activities.OrderProcessingWorkflow
{
    public class GetProductsCatalogActivity : WorkflowActivity<IReadOnlyList<Guid>, IReadOnlyList<ProductSummaryDto>>
    {
        

        public GetProductsCatalogActivity()
        {
            
        }

        public override async Task<IReadOnlyList<ProductSummaryDto>> RunAsync(WorkflowActivityContext context,IReadOnlyList<Guid> productIds)
        {
            var validIds = productIds
                .Where(id => id != Guid.Empty)
                .Distinct()
                .ToList();

            if (validIds.Count == 0)
            {
                return [];
            }
            using var httpClient = DaprClient.CreateInvokeHttpClient("productcatalogservice");
            using var response = await httpClient.PostAsJsonAsync("api/internalproducts/BatchQuery", new { Ids = validIds });

            response.EnsureSuccessStatusCode();

            var products = await response.Content.ReadFromJsonAsync<List<ProductSummaryDto>>();
            return products ?? [];
        }
    }
}
