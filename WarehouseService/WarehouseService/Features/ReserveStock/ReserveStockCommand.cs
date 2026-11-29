using MediatR;

namespace WarehouseService.Features.ReserveStock
{
    public record ReserveStockCommand(Guid ReservationId, IReadOnlyList<ReserveStockItem> Items) : IRequest<bool>;
}
