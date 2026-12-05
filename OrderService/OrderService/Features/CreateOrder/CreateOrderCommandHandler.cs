using Dapr.Client;
using MediatR;
using OrderService.Features.Shared;

namespace OrderService.Features.CreateOrder
{
    public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, string>
    {
        private readonly DaprClient _daprClient;

        public CreateOrderCommandHandler(DaprClient daprClient)
        {
            _daprClient = daprClient;
        }

        public async Task<string> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
        {

            var trimmedFirstName = request.FirstName?.Trim() ?? string.Empty;
            var trimmedLastName = request.LastName?.Trim() ?? string.Empty;

            var trimmedShipping = request.ShippingAddress.Trimmed();
            var trimmedBilling = request.BillingAddress.Trimmed();





        await _daprClient.PublishEventAsync(
                pubsubName: "orderpubsub",
                topicName: "order-start-workflow",
                data: request,
                cancellationToken: cancellationToken
            );

            return "Order started successfully.";

        }
    }
}