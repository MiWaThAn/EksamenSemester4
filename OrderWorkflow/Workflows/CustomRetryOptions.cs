using Dapr.Workflow;

namespace OrderWorkflow.Workflows
{
    public static class CustomRetryOptions
    {
        public static WorkflowTaskOptions DefaultStatusOptions() => new()
        {
            RetryPolicy = new WorkflowRetryPolicy(
                maxNumberOfAttempts: 4,
                firstRetryInterval: TimeSpan.FromSeconds(30),
                backoffCoefficient: 2.0,
                maxRetryInterval: TimeSpan.FromSeconds(240),
                retryTimeout: TimeSpan.FromSeconds(240))
        };
    }
}
