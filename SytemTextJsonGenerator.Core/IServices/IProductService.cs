using SytemTextJsonGenerator.Core.Models;

namespace SytemTextJsonGenerator.Core.IServices;

public interface IProductService
{
    Task<List<Product>> GetProductsAsync();
}
