namespace Bandaid.Data.Entities;

/// <summary>A supplier. Both legacy apps keep their own copy of the vendor
/// master — deliberate, realistic duplication.</summary>
public class Vendor
{
    public int Id { get; set; }
    public required string VendorCode { get; set; }
    public required string Name { get; set; }
    /// <summary>ISO 3166-1 alpha-2, e.g. "BE".</summary>
    public required string Country { get; set; }
    public required string PaymentTerms { get; set; }
}
