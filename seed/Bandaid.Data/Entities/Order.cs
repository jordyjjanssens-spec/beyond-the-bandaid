namespace Bandaid.Data.Entities;

/// <summary>A purchase order in LedgerMaster 98.</summary>
public class Order
{
    public int Id { get; set; }
    public required string OrderNumber { get; set; }
    public int VendorId { get; set; }
    public DateTime CreatedUtc { get; set; }
    /// <summary>DRAFT | POSTED.</summary>
    public required string Status { get; set; }
    /// <summary>Assigned on posting; shown only on the printable confirmation page.</summary>
    public string? ConfirmationNumber { get; set; }
    public List<OrderLine> Lines { get; set; } = [];
}
