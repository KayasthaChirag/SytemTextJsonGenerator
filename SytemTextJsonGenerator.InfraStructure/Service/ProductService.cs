using SytemTextJsonGenerator.Core.IServices;
using SytemTextJsonGenerator.Core.Models;

namespace SytemTextJsonGenerator.InfraStructure.Service;

public class ProductService : IProductService
{
    public async Task<List<Product>> GetProductsAsync()
    {
        var products = new List<Product>
        {
            new Product
            {
                Id = 1,
                Name = "Gaming Laptop",
                Desc = "High performance laptop",
                Weight = 2.5m,
                Height = 2.0m,
                Color = "Black"
            },
            new Product
            {
                Id = 2,
                Name = "Wireless Mouse",
                Desc = "Ergonomic mouse",
                Weight = 0.2m,
                Height = 0.1m,
                Color = "White"
            }
        };

        return products;
    }
}
