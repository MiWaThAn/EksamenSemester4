using MediatR;
using OrderService.Repositories.OrderRepository;

namespace OrderService.Features.OrderProcessingWorkflow.MarkOrderFailed
{
    public sealed class MarkOrderFailedCommandHandler : IRequestHandler<MarkOrderFailedCommand>
    {
        private readonly IOrderRepository _orderRepository;

        public MarkOrderFailedCommandHandler(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }

        public async Task Handle(MarkOrderFailedCommand request, CancellationToken cancellationToken)
        {
            var order = await _orderRepository.GetByIdAsync(request.OrderId, cancellationToken)
                ?? throw new KeyNotFoundException($"Order '{request.OrderId}' was not found.");

            order.MarkAsFailed();
            await _orderRepository.SaveChangesAsync();
        }
    }
}
