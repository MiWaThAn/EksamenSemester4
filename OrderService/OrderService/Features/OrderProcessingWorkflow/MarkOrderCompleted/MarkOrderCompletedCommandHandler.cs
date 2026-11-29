using MediatR;
using OrderService.Repositories.OrderRepository;

namespace OrderService.Features.OrderProcessingWorkflow.MarkOrderCompleted
{
    public class MarkOrderCompletedCommandHandler : IRequestHandler<MarkOrderCompletedCommand>
    {
        private readonly IOrderRepository _orderRepository;

        public MarkOrderCompletedCommandHandler(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }

        public async Task Handle(MarkOrderCompletedCommand request, CancellationToken cancellationToken)
        {
            var order = await _orderRepository.GetByIdAsync(request.OrderId, cancellationToken)
                ?? throw new KeyNotFoundException($"Order '{request.OrderId}' was not found.");

            order.MarkAsCompleted();
            await _orderRepository.SaveChangesAsync();
        }
    }
}
