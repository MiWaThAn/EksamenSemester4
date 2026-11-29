using MediatR;

namespace WarehouseService.Features.ReleaseStock
{
    public record ReleaseStockCommand(Guid ReservationId) : IRequest;
}
