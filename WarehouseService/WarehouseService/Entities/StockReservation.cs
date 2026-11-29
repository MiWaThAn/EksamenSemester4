namespace WarehouseService.Entities
{
    public class StockReservation
    {
        public Guid Id { get; private set; } = Guid.NewGuid();
        public Guid ReservationId { get; private set; }
        public Guid ProductId { get; private set; }
        public int Quantity { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime? ReleasedAt { get; private set; }

        public bool IsReleased => ReleasedAt != null;

        private StockReservation() { } // FOR ENTITY FRAMEWOrk

        private StockReservation(Guid reservationId, Guid productId, int quantity, DateTime createdAt)
        {
            if (reservationId == Guid.Empty)
                throw new ArgumentException("ReservationId cannot be empty.", nameof(reservationId));

            if (productId == Guid.Empty)
                throw new ArgumentException("ProductId cannot be empty.", nameof(productId));

            if (quantity <= 0)
                throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be more than 0.");

            ReservationId = reservationId;
            ProductId = productId;
            Quantity = quantity;
            CreatedAt = createdAt;
        }

        public static StockReservation Create(Guid reservationId, Guid productId, int quantity, DateTime createdAt)
        {
            return new StockReservation(reservationId, productId, quantity, createdAt);
        }


        public void MarkReleased(DateTime releasedAt)
        {
            if (ReleasedAt == null)
            {
                ReleasedAt = releasedAt;
            }
        }
    }
}