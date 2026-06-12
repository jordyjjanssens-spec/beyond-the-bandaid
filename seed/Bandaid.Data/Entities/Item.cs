namespace Bandaid.Data.Entities;

/// <summary>An item in VeteranERP's item master.</summary>
public class Item
{
    /// <summary>Internal item number, e.g. "ITM-10001". Primary key.</summary>
    public required string InternalItemNumber { get; set; }
    public required string Description { get; set; }
    /// <summary>Category code, e.g. FAST (fasteners), ELEC, SAFE, TOOL, OFFC.</summary>
    public required string Category { get; set; }
    public required string GlAccount { get; set; }
    public decimal ContractPrice { get; set; }
    public required string Unit { get; set; }
    public bool IsActive { get; set; } = true;
}
