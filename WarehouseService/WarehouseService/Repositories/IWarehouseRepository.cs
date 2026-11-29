using WarehouseService.Entities;

namespace WarehouseService.Repositories
{
    public interface IWarehouseRepository
    {

        Task AddAsync(WarehouseInfo warehouseInfo, CancellationToken cancellation);
             
        Task<WarehouseInfo?> GetByIdAsync(Guid id, CancellationToken cancellation);

        Task<WarehouseInfo?> GetByProductIdAsync(Guid id, CancellationToken cancellation);
        Task UpdateAsync(WarehouseInfo warehouseInfo, CancellationToken cancellation);
        
        Task DeleteAsync(WarehouseInfo warehouseInfo, CancellationToken cancellation);


        Task<int> SaveChangesAsync(CancellationToken cancellation);

    }
}
