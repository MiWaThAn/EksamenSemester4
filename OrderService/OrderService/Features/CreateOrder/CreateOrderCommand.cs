using MediatR;
using OrderService.Features.Shared;

namespace OrderService.Features.CreateOrder
{
    public record CreateOrderCommand(
        Guid CustomerId,
    string FirstName,
    string LastName,
    AddressDto ShippingAddress,
    AddressDto BillingAddress) : IRequest<string>;
}
