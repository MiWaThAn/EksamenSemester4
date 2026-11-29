using MediatR;

namespace OrderService.Features.OrderProcessingWorkflow.MarkOrderCompleted
{
    public record MarkOrderCompletedCommand(Guid OrderId) : IRequest;
}
