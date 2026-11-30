namespace WarehouseService.Entities
{
    public class WarehouseInfo
    {
        public Guid ShelfId { get; set; } = Guid.NewGuid(); //Only public becaue of seeding
        public int StockAmount { get; private set; }
        public Guid? ProductId { get; private set; } 
        public string ShelfColumn { get; private set; } = string.Empty;

        public string ShelfRow { get; private set; } = string.Empty;

        private WarehouseInfo() { } //FOR ENTITY FRAMEWORK

        private WarehouseInfo(string shelfColumn, string shelfRow)
        {
            UpdateShelfColumn(shelfColumn);
            UpdateShelfRow(shelfRow);



        }
        public static WarehouseInfo Create(string shelfColumn, string shelfRow)
        {
            return new WarehouseInfo(shelfColumn, shelfRow);
        }


        public void AssignProduct(Guid productId, int stockAmount)
        {
            if (productId == Guid.Empty)
            {
                throw new ArgumentException("ProductId cannot be empty.", nameof(productId));
            }

            if (stockAmount < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(stockAmount), "Stock amount cant be less than 0.");
            }

            ProductId = productId;
            StockAmount = stockAmount;
        }

        public void ReserveStock(int quantity)
        {
            if (quantity <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be higher than 0.");
            }

            if (ProductId is null || ProductId == Guid.Empty)
            {
                throw new InvalidOperationException("Cannot reserve stock on a shelf without an assigned product.");
            }

            if (StockAmount < quantity)
            {
                throw new InvalidOperationException($"Not enough stock on shelf {ShelfId}. Available: {StockAmount}, requested: {quantity}.");
            }

            StockAmount -= quantity;
        }

        public void ReleaseStock(int quantity)
        {
            if (quantity <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be greater than 0.");
            }

            StockAmount += quantity;
        }

        private void UpdateShelfColumn(string shelfColumn)
        {
            if (string.IsNullOrWhiteSpace(shelfColumn))
            {
                throw new ArgumentException("Shelf column cannot be empty.", nameof(shelfColumn));
            }

            ShelfColumn = shelfColumn.Trim();
        }

        private void UpdateShelfRow(string shelfRow)
        {
            if (string.IsNullOrWhiteSpace(shelfRow))
            {
                throw new ArgumentException("Shelf row cannot be empty.", nameof(shelfRow));
            }

            ShelfRow = shelfRow.Trim();
        }
    }
}
