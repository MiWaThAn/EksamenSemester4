using Dapr;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OrderService.Events.OrderProcessingWorkflowEvents.OrderStatusEvents;
using OrderService.Features.OrderProcessingWorkflow.MarkOrderCompleted;
using OrderService.Features.OrderProcessingWorkflow.MarkOrderFailed;
using OrderService.Features.OrderProcessingWorkflow.MarkOrderPacked;
using OrderService.Features.OrderProcessingWorkflow.MarkOrderPaid;

namespace OrderService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [AllowAnonymous]
    public sealed class OrderStatusEventsController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<OrderStatusEventsController> _logger;

        public OrderStatusEventsController(IMediator mediator, ILogger<OrderStatusEventsController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        [HttpPost("order-paid")]
        [Topic("orderpubsub", "order-paid")]
        public async Task<IActionResult> HandleOrderPaid(OrderPaymentCompletedEvent payload, CancellationToken cancellationToken)
        {
            await _mediator.Send(new MarkOrderPaidCommand(payload.OrderId), cancellationToken);

            _logger.LogInformation(
                "Order {OrderId} marked as Paid for workflow {WorkflowInstanceId}",
                payload.OrderId,
                payload.WorkflowInstanceId);

            return Ok();
        }

        [HttpPost("order-packed")]
        [Topic("orderpubsub", "order-packed")]
        public async Task<IActionResult> HandleOrderPacked(OrderPackingCompletedEvent payload, CancellationToken cancellationToken)
        {
            await _mediator.Send(new MarkOrderPackedCommand(payload.OrderId), cancellationToken);

            _logger.LogInformation(
                "Order {OrderId} marked as Packed for workflow {WorkflowInstanceId}",
                payload.OrderId,
                payload.WorkflowInstanceId);

            return Ok();
        }

        [HttpPost("order-completed")]
        [Topic("orderpubsub", "order-completed")]
        public async Task<IActionResult> HandleOrderCompleted(OrderCompletionRequestedEvent payload, CancellationToken cancellationToken)
        {
            await _mediator.Send(new MarkOrderCompletedCommand(payload.OrderId), cancellationToken);

            _logger.LogInformation(
                "Order {OrderId} marked as Completed for workflow {WorkflowInstanceId}",
                payload.OrderId,
                payload.WorkflowInstanceId);

            return Ok();
        }

        [HttpPost("order-failed")]
        [Topic("orderpubsub", "order-failed")]
        public async Task<IActionResult> HandleOrderFailed(OrderFailedEvent payload, CancellationToken cancellationToken)
        {
            await _mediator.Send(new MarkOrderFailedCommand(payload.OrderId, payload.Reason), cancellationToken);

            _logger.LogWarning(
                "Order {OrderId} marked as Failed for workflow {WorkflowInstanceId}. Reason: {Reason}",
                payload.OrderId,
                payload.WorkflowInstanceId,
                payload.Reason ?? "Not specified");

            return Ok();
        }



    }
}
