using MediatR;
using Microsoft.EntityFrameworkCore;
using WarehouseService.Data;
using WarehouseService.Repositories;
using WarehouseService.Repositories.StockReservationRepository;

namespace WarehouseService.Features.ReleaseStock
{
    public class ReleaseStockCommandHandler : IRequestHandler<ReleaseStockCommand>
    {
        private const int MaxAttempts = 3;
        private readonly WarehouseDbContext _context;
        private readonly IWarehouseRepository _warehouseRepository;
        private readonly IStockReservationRepository _reservationRepository;
        private readonly ILogger<ReleaseStockCommandHandler> _logger;

        public ReleaseStockCommandHandler(WarehouseDbContext context, IWarehouseRepository warehouseRepository, IStockReservationRepository reservationRepository, ILogger<ReleaseStockCommandHandler> logger)
        {
            _context = context;
            _warehouseRepository = warehouseRepository;
            _reservationRepository = reservationRepository;
            _logger = logger;
        }

        public async Task Handle(ReleaseStockCommand request, CancellationToken cancellationToken)
        {
            if (request.ReservationId == Guid.Empty)
            {
                _logger.LogWarning("Received ReleaseStockCommand with empty ReservationId.");
                return;
            }

            for (var attempt = 1; attempt <= MaxAttempts; attempt++)
            {
                _context.ChangeTracker.Clear();

                try
                {
                    var pendingReservations = await _reservationRepository
                        .GetUnreleasedByReservationIdAsync(request.ReservationId, cancellationToken);

                    if (pendingReservations.Count == 0)
                    {
                        _logger.LogInformation("Reservation {ReservationId} has no unreleased stock (Maybe its already released??). Skipping.", request.ReservationId);
                        return;
                    }

                    var now = DateTime.UtcNow;

                    foreach (var reservation in pendingReservations)
                    {
                        var shelf = await _warehouseRepository.GetByProductIdAsync(reservation.ProductId, cancellationToken);

                        if (shelf is not null)
                        {
                            shelf.ReleaseStock(reservation.Quantity);
                        }
                        else
                        {
                            _logger.LogWarning(
                                "Shelf not found for ProductId {ProductId} while releasing reservation {ReservationId}.",
                                reservation.ProductId,
                                request.ReservationId);
                        }

                        reservation.MarkReleased(now);
                    }

                    await _reservationRepository.SaveChangesAsync(cancellationToken);

                    _logger.LogInformation(
                        "Released stock for reservation {ReservationId} on attempt {Attempt}.",
                        request.ReservationId,
                        attempt);
                    return;
                }
                catch (DbUpdateConcurrencyException ex) when (attempt < MaxAttempts)
                {
                    _logger.LogWarning(
                        ex,
                        "Concurrency conflict while releasing reservation {ReservationId} on attempt {Attempt}/{MaxAttempts}. Retrying...",
                        request.ReservationId,
                        attempt,
                        MaxAttempts);
                }
            }

            throw new InvalidOperationException(
                $"Failed to release stock for reservation '{request.ReservationId}' after {MaxAttempts} attempts due to concurrency conflicts.");
        }
    }
}
