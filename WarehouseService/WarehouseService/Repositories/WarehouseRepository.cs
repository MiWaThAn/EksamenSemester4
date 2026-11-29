using Microsoft.EntityFrameworkCore;
using WarehouseService.Data;
using WarehouseService.Entities;

namespace WarehouseService.Repositories
{
    public class WarehouseRepository : IWarehouseRepository
    {
        private readonly WarehouseDbContext _context;

        public WarehouseRepository(WarehouseDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(WarehouseInfo warehouseInfo, CancellationToken cancellationToken = default)
        {
            await _context.WarehouseInfos.AddAsync(warehouseInfo, cancellationToken);
        }

        public async Task<WarehouseInfo?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _context.WarehouseInfos
                .FirstOrDefaultAsync(x => x.ShelfId == id, cancellationToken);
        }

        public async Task<WarehouseInfo?> GetByProductIdAsync(Guid productId, CancellationToken cancellationToken = default)
        {
            return await _context.WarehouseInfos
                .FirstOrDefaultAsync(x => x.ProductId == productId, cancellationToken);
        }

        public Task UpdateAsync(WarehouseInfo warehouseInfo, CancellationToken cancellationToken = default)
        {
            if (_context.Entry(warehouseInfo).State == EntityState.Detached)
            {
                _context.WarehouseInfos.Update(warehouseInfo);
            }

            return Task.CompletedTask;
        }

        public Task DeleteAsync(WarehouseInfo warehouseInfo, CancellationToken cancellationToken = default)
        {
            _context.WarehouseInfos.Remove(warehouseInfo);
            return Task.CompletedTask;
        }

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }
    }
}