using Microsoft.AspNetCore.Mvc;
using SytemTextJsonGenerator.Core.IServices;
using SytemTextJsonGenerator.Core.Models;

namespace SytemTextJsonGenerator.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet("GetProducts")]
        public async Task<IActionResult> GetPdoducts()
        {
            var products = await _productService.GetProductsAsync();
            return Ok(products);
        }
    }
}
