using WarehouseService.Data;
using WarehouseService.Entities;
using Microsoft.EntityFrameworkCore;

namespace WarehouseService.Repositories.StockReservationRepository
{
    public class StockReservationRepository : IStockReservationRepository
    {
        private readonly WarehouseDbContext _context;

        public StockReservationRepository(WarehouseDbContext context)
        {
            _context = context;
        }

        public async Task<bool> ExistsByReservationIdAsync(Guid reservationId, CancellationToken cancellationToken = default)
        {
            return await _context.StockReservations.AnyAsync(r => r.ReservationId == reservationId, cancellationToken);
        }

        public async Task<List<StockReservation>> GetUnreleasedByReservationIdAsync(Guid reservationId, CancellationToken cancellationToken = default)
        {

            return await _context.StockReservations.Where(r => r.ReservationId == reservationId && r.ReleasedAt == null).ToListAsync(cancellationToken);
        }

        public async Task AddRangeAsync(IEnumerable<StockReservation> reservations, CancellationToken cancellationToken = default)
        {
            await _context.StockReservations.AddRangeAsync(reservations, cancellationToken);
        }

        public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
