using Microsoft.EntityFrameworkCore;
using WarehouseService.Entities;

namespace WarehouseService.Data
{
    public class WarehouseDbContext : DbContext
    {
        public WarehouseDbContext(DbContextOptions<WarehouseDbContext> options) : base(options)
        {
        }

        public DbSet<WarehouseInfo> WarehouseInfos => Set<WarehouseInfo>();
        public DbSet<StockReservation> StockReservations => Set<StockReservation>();
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<WarehouseInfo>(entity =>
            {
                entity.HasKey(x => x.ShelfId);

                entity.Property(x => x.ShelfId)
                    .ValueGeneratedNever(); 

                entity.Property(x => x.StockAmount)
                    .IsRequired().IsConcurrencyToken();

                entity.Property(x => x.ProductId);

                entity.Property(x => x.ShelfColumn)
                    .HasMaxLength(32)
                    .IsRequired();

                entity.Property(x => x.ShelfRow)
                    .HasMaxLength(32)
                    .IsRequired();

                entity.HasIndex(x => x.ProductId);
            });

            modelBuilder.Entity<StockReservation>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.Property(x => x.Id)
                    .ValueGeneratedNever();

                entity.Property(x => x.ReservationId)
                    .IsRequired();

                entity.Property(x => x.ProductId)
                    .IsRequired();

                entity.Property(x => x.Quantity)
                    .IsRequired();

                entity.Property(x => x.CreatedAt)
                    .IsRequired();

                entity.Property(x => x.ReleasedAt);

                entity.HasIndex(x => new { x.ReservationId, x.ProductId }).IsUnique();
            });
        }
    }
}