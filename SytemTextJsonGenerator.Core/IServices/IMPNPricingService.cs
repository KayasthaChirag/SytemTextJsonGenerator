using SytemTextJsonGenerator.Core.Models;

namespace SytemTextJsonGenerator.Core.IServices;

public interface IMPNPricingService
{
    Task<List<MPNPricing>> GetMPNPricingsAsync();
}
