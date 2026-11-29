using MediatR;
using OrderService.Repositories.OrderRepository;

namespace OrderService.Features.OrderProcessingWorkflow.MarkOrderPaid
{
    public class MarkOrderPaidCommandHandler : IRequestHandler<MarkOrderPaidCommand>
    {
        private readonly IOrderRepository _orderRepository;

        public MarkOrderPaidCommandHandler(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }

        public async Task Handle(MarkOrderPaidCommand request, CancellationToken cancellationToken)
        {
            var order = await _orderRepository.GetByIdAsync(request.OrderId, cancellationToken) ?? throw new KeyNotFoundException($"Order '{request.OrderId}' was not found.");

            order.MarkAsPaid();
            await _orderRepository.SaveChangesAsync();
        }
    }
}
