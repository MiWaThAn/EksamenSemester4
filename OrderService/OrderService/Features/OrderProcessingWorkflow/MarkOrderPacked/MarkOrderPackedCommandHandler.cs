using MediatR;
using OrderService.Repositories.OrderRepository;

namespace OrderService.Features.OrderProcessingWorkflow.MarkOrderPacked
{
    public class MarkOrderPackedCommandHandler : IRequestHandler<MarkOrderPackedCommand>
    {
        private readonly IOrderRepository _orderRepository;

        public MarkOrderPackedCommandHandler(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }

        public async Task Handle(MarkOrderPackedCommand request, CancellationToken cancellationToken)
        {
            var order = await _orderRepository.GetByIdAsync(request.OrderId, cancellationToken)
                ?? throw new KeyNotFoundException($"Order '{request.OrderId}' was not found.");

            order.MarkAsPacked();
            await _orderRepository.SaveChangesAsync();
        }
    }
}
