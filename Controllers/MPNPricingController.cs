using Microsoft.AspNetCore.Mvc;
using SytemTextJsonGenerator.Core.IServices;
using SytemTextJsonGenerator.Core.Models;

namespace SytemTextJsonGenerator.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MPNPricingController : ControllerBase
    {
        private readonly IMPNPricingService _mPNPricingService;

        public MPNPricingController(IMPNPricingService mPNPricingService)
        {
            _mPNPricingService = mPNPricingService;
        }

        [HttpGet("GetMPNPricings")]
        public async Task<IActionResult> GetMPNPricings()
        {
            var mPnPricings = await _mPNPricingService.GetMPNPricingsAsync();
            return Ok(mPnPricings);
        }

        [HttpGet("GetMPNPricingsNewtonSoft")]
        public async Task<IActionResult> GetMPNPricingsNewtonSoft()
        {
            var mPnPricings = await _mPNPricingService.GetMPNPricingsNewTonSoftAsync();
            return Ok(mPnPricings);
        }
    }
}
