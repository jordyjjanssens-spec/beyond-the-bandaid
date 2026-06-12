namespace Bandaid.Data.Entities;

public class OrderLine
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    /// <summary>Null when the item could not be identified (exception case).</summary>
    public string? InternalItemNumber { get; set; }
    public required string Description { get; set; }
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public string? CostCenterCode { get; set; }
    public string? TaxCode { get; set; }
}
