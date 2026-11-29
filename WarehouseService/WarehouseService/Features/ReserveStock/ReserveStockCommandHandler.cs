using MediatR;
using Microsoft.EntityFrameworkCore;
using WarehouseService.Data;
using WarehouseService.Entities;
using WarehouseService.Repositories;
using WarehouseService.Repositories.StockReservationRepository;

namespace WarehouseService.Features.ReserveStock
{
    public class ReserveStockCommandHandler : IRequestHandler<ReserveStockCommand, bool>
    {
        private const int MaxAttempts = 3;
        private readonly IWarehouseRepository _warehouseRepository;
        private readonly IStockReservationRepository _reservationRepository;
        private readonly WarehouseDbContext _context;
        private readonly ILogger<ReserveStockCommandHandler> _logger;

        public ReserveStockCommandHandler(IWarehouseRepository warehouseRepository, IStockReservationRepository reservationRepository, WarehouseDbContext context, ILogger<ReserveStockCommandHandler> logger)
        {
            _warehouseRepository = warehouseRepository;
            _reservationRepository = reservationRepository;
            _context = context;
            _logger = logger;
        }

        public async Task<bool> Handle(ReserveStockCommand request, CancellationToken cancellationToken)
        {
            if (request.ReservationId == Guid.Empty || request.Items.Count == 0)
            {
                _logger.LogWarning("Invalid ReserveStockCommand for ReservationId {ReservationId} with {ItemCount} items", request.ReservationId, request.Items.Count);
                return false;
            }

            for (var attempt = 1; attempt <= MaxAttempts; attempt++)
            {
                _context.ChangeTracker.Clear();

                try
                {
                    var alreadyReserved = await _reservationRepository
                        .ExistsByReservationIdAsync(request.ReservationId, cancellationToken);

                    if (alreadyReserved)
                    {
                        _logger.LogInformation("Reservation {ReservationId} already exists. Skipping duplicate reservation.", request.ReservationId);
                        return true;
                    }

                    var now = DateTime.UtcNow;
                    var reservations = new List<StockReservation>(request.Items.Count);

                    foreach (var item in request.Items)
                    {
                        var shelf = await _warehouseRepository.GetByProductIdAsync(item.ProductId, cancellationToken);

                        if (shelf is null)
                        {
                            _logger.LogWarning("No shelf found for product {ProductId} during reservation {ReservationId}", item.ProductId, request.ReservationId);
                            return false;
                        }

                        shelf.ReserveStock(item.Quantity);

                        reservations.Add(StockReservation.Create(reservationId: request.ReservationId, productId: item.ProductId, quantity: item.Quantity, createdAt: now));
                    }

                    await _reservationRepository.AddRangeAsync(reservations, cancellationToken);
                    await _warehouseRepository.SaveChangesAsync(cancellationToken);

                    _logger.LogInformation("Reserved stock and saved {Count} reservations for {ReservationId} on attempt {Attempt}", reservations.Count, request.ReservationId, attempt);

                    return true;
                }
                catch (DbUpdateConcurrencyException ex) when (attempt < MaxAttempts)
                {
                    _logger.LogWarning(ex,"Concurrency conflict during reservation {ReservationId} on attempt {Attempt}/{MaxAttempts}. Retrying...", request.ReservationId, attempt, MaxAttempts);
                }
                catch (InvalidOperationException ex)
                {
                    _logger.LogWarning(ex, "Could not reserve stock for reservation {ReservationId}: {Reason}", request.ReservationId, ex.Message);
                    return false;
                }
            }

            _logger.LogWarning("All attempts {MaxAttempts} has been used because of concurrency conflicts for reservation {ReservationId}", MaxAttempts, request.ReservationId);

            return false;
        }
    }
}