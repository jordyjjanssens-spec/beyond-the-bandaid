namespace Bandaid.Data.Entities;

public class TaxCode
{
    /// <summary>e.g. "V21". Primary key.</summary>
    public required string Code { get; set; }
    public required string Description { get; set; }
    public decimal RatePercent { get; set; }
}
