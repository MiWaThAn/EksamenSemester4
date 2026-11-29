using MediatR;

namespace OrderService.Features.OrderProcessingWorkflow.MarkOrderFailed
{
    public record MarkOrderFailedCommand(Guid OrderId, string? Reason = null) : IRequest;
}
