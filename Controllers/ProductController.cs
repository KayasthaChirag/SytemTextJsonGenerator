using Microsoft.AspNetCore.Mvc;

namespace SytemTextJsonGenerator.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        [HttpGet("GetProducts")]
        public async Task<IActionResult> GetPdoducts()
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

            return Ok(products);
        }
    }
}
