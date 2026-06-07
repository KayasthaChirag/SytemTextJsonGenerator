using SytemTextJsonGenerator.Core.IServices;
using SytemTextJsonGenerator.Core.Models;

namespace SytemTextJsonGenerator.InfraStructure.Service;

public class MPNPricingService : IMPNPricingService
{
    public async Task<List<MPNPricing>> GetMPNPricingsAsync()
    {
        var mPnPricings = new List<MPNPricing>
        {
            new MPNPricing
            {
                ManufacturePartNumber = "MPN-001",
                Manufacture = "Manufacturer A",
                SKU = "SKU-001",
                Supplier = "Supplier X",
                Description = "Sample part 1",
                LifeCycle = "Active",
                RoHS = "Yes",
                NCNR = "No",
                QtyBreak = 100,
                UnitPrice = 1.25,
                TimeStamp = DateTime.Now,
                AuthoRizeResaller = true
            },
            new MPNPricing
            {
                ManufacturePartNumber = "MPN-002",
                Manufacture = "Manufacturer B",
                SKU = "SKU-002",
                Supplier = "Supplier Y",
                Description = "Sample part 2",
                LifeCycle = "End of Life",
                RoHS = "No",
                NCNR = "Yes",
                QtyBreak = 500,
                UnitPrice = 0.75,
                TimeStamp = DateTime.Now,
                AuthoRizeResaller = false
            }
        };

        return mPnPricings;
    }
}
