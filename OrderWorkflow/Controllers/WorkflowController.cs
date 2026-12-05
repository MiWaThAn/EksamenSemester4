using Dapr;
using Dapr.Workflow;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OrderWorkflow.Models.OrderProcessing.Events;
using OrderWorkflow.Models.OrderProcessing.Requests;
using OrderWorkflow.Models.OrderProcessing.Results;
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
        [Topic("orderpubsub", "order-start-workflow")]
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

       
        [HttpGet("{instanceId}")]
        public async Task<IActionResult> GetWorkflowStatus(string instanceId,CancellationToken cancellationToken)
        {
            var state = await _workflowClient.GetWorkflowStateAsync(instanceId: instanceId, getInputsAndOutputs: true, cancellationToken);

            if (state is null)
            {
                return NotFound();
            }

            return Ok(new
            {
                InstanceId = instanceId,
                RuntimeStatus = state.RuntimeStatus.ToString(),
                state.CreatedAt,
                state.LastUpdatedAt,
                Input = state.ReadInputAs<OrderProcessingInput>(),
                Output = state.ReadOutputAs<OrderProcessingResult>(),
                FailureDetails = state.FailureDetails
            });
        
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

        [HttpPost("order-packed")]
        [Topic("orderpubsub", "order-packed")]
        public async Task<IActionResult> OnOrderPacked(OrderIsPackedEvent payload, CancellationToken cancellationToken)
        {
            await _workflowClient.RaiseEventAsync(
                instanceId: payload.WorkflowInstanceId,
                eventName: "OrderPacked",
                eventPayload: payload.Status,
                 cancellationToken);

            return Ok();
        }
    }





}

