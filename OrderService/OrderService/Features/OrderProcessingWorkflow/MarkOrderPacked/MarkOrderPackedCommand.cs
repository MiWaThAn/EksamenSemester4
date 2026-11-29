using MediatR;

namespace OrderService.Features.OrderProcessingWorkflow.MarkOrderPacked
{
    public record MarkOrderPackedCommand(Guid OrderId) : IRequest;
}
