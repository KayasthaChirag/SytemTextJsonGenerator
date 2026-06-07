namespace SytemTextJsonGenerator.Core.Models;

public class MPNPricing
{
    public string ManufacturePartNumber { get; set; } = string.Empty;
    public string Manufacture { get; set; } = string.Empty;
    public string SKU { get; set; } = string.Empty;
    public string Supplier { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string LifeCycle { get; set; } = string.Empty;
    public string RoHS { get; set; } = string.Empty;
    public string NCNR { get; set; } = string.Empty;
    public double QtyBreak { get; set; }
    public double UnitPrice { get; set; }
    public DateTime TimeStamp { get; set; }
    public bool AuthoRizeResaller { get; set; }
}
