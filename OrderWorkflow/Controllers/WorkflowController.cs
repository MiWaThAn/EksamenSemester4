using Dapr;
using Dapr.Workflow;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OrderWorkflow.Models.OrderProcessing.Events;
using OrderWorkflow.Models.OrderProcessing.Requests;
using OrderWorkflow.Workflows;

namespace OrderWorkflow.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class WorkflowController : ControllerBase
    {
        private readonly DaprWorkflowClient _workflowClient;

        public WorkflowController(DaprWorkflowClient workflowClient)
        {
            _workflowClient = workflowClient;
        }





        [HttpPost]
        public async Task<IActionResult> StartOrderWorkflow(
        [FromBody] OrderProcessingInput input, CancellationToken cancellationToken)
        {
            var instanceId = $"order-{Guid.NewGuid()}";

            await _workflowClient.ScheduleNewWorkflowAsync(
                name: nameof(OrderProcessingWorkflow),
                instanceId: instanceId,
                input: input);

            return Accepted(
                $"/api/order-workflows/{instanceId}",
                new { instanceId, statusUrl = $"/api/order-workflows/{instanceId}" });
        }






        [HttpPost("order-created")]
        [Topic("orderpubsub", "order-created")]
        public async Task<IActionResult> OnOrderCreated(OrderCreatedEvent payload)
        {
            await _workflowClient.RaiseEventAsync
                (
                instanceId: payload.WorkflowInstanceId,
                eventName: "OrderCreated",
                eventPayload: payload  
                );

            return Ok();
        }
    }





}
}
