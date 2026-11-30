using ProductCatalogService.Entities;
using ProductCatalogService.Repositories;

namespace ProductCatalogService.Data
{
       public class ProductDbSeeding
       {
           
            private readonly IProductRepository _productRepository;
            public ProductDbSeeding(IProductRepository productRepository)
            {
                
                _productRepository = productRepository;
            }

            public async Task SeedAsync(CancellationToken cancellationToken = default)
            {



                string barcode1 = "123456789";
                
            
            try { 
                var existProd1 = await _productRepository.GetByBarcodeAsync(barcode1);
                if (existProd1 == null)
                {
                    var product = Product.Create(
                        name: "ProductTest1",
                        price: 200,
                        description: "Greatest product ever!",
                        imageUrl: null,
                        size: "M",
                        color: "Blue",
                        category: "General",
                        barcode: barcode1);
                    product.Id = Guid.Parse("11111111-1111-1111-1111-111111111111");
                    await _productRepository.AddAsync(product);
                }
            }
            catch
            {
                Console.WriteLine("Ups");
            }

            try
            {
                string barcode2 = "987654321";
                var existProd2 = await _productRepository.GetByBarcodeAsync(barcode2);
                if (existProd2 == null)
                {
                    var product = Product.Create(
                        name: "ProductTest2",
                        price: 100,
                        description: "Second Greatest product ever!",
                        imageUrl: null,
                        size: "L",
                        color: "Red",
                        category: "General",
                        barcode: barcode2);
                    product.Id = Guid.Parse("22222222-2222-2222-2222-222222222222");
                    await _productRepository.AddAsync(product);
                    
                }
            }
            catch
            {
                Console.WriteLine("Ups");
            }

               



            await _productRepository.SaveChangesAsync();
            }


       }
    
}
