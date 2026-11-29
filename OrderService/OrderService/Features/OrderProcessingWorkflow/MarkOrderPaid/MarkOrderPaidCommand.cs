using MediatR;

namespace OrderService.Features.OrderProcessingWorkflow.MarkOrderPaid
{
    public record MarkOrderPaidCommand(Guid OrderId) : IRequest;
}
