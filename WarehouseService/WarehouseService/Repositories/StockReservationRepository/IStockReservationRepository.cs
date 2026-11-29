using WarehouseService.Entities;

namespace WarehouseService.Repositories.StockReservationRepository
{
    public interface IStockReservationRepository
    {
        Task<bool> ExistsByReservationIdAsync(Guid reservationId, CancellationToken cancellationToken = default);
        Task<List<StockReservation>> GetUnreleasedByReservationIdAsync(Guid reservationId, CancellationToken cancellationToken = default);
        Task AddRangeAsync(IEnumerable<StockReservation> reservations, CancellationToken cancellationToken = default);
        Task SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
