using WarehouseService.Entities;
using WarehouseService.Repositories;

namespace WarehouseService.Data
{
    public class WarehouseDbSeeding
    {

        private readonly IWarehouseRepository _warehouseRepository;
        public WarehouseDbSeeding(IWarehouseRepository warehouseRepository)
        {

            _warehouseRepository = warehouseRepository;
        }

        public async Task SeedAsync(CancellationToken cancellationToken = default)
        {

            try
            {
                Guid productId = Guid.Parse("11111111-1111-1111-1111-111111111111");
                var existing = await _warehouseRepository.GetByIdAsync(productId, cancellationToken);
                if (existing == null)
                { 
                var warehouseInfo = WarehouseInfo.Create("1", "1");
                
                warehouseInfo.AssignProduct(productId,9999 );
                warehouseInfo.ShelfId = productId;
                await _warehouseRepository.AddAsync(warehouseInfo, cancellationToken);
                }
            }
            catch
            {
                Console.WriteLine("Ups");
            }

            try
            {
                Guid productId = Guid.Parse("22222222-2222-2222-2222-222222222222");
                var existing = await _warehouseRepository.GetByIdAsync(productId, cancellationToken);
                if (existing == null)
                {

                    var warehouseInfo = WarehouseInfo.Create("1", "2");

                    warehouseInfo.AssignProduct(productId, 5);
                    warehouseInfo.ShelfId = productId;
                    await _warehouseRepository.AddAsync(warehouseInfo, cancellationToken);
                }
            }
            catch
            {
                Console.WriteLine("Ups");
            }





            await _warehouseRepository.SaveChangesAsync(cancellationToken);
        }


    }
}
