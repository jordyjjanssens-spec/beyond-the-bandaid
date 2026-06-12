namespace Bandaid.Data.Entities;

/// <summary>Maps a vendor's own item code to an internal item.
/// Deliberately incomplete: some items have no mapping for some vendors,
/// which forces fuzzy matching in Act 3 (and pain in Act 2).</summary>
public class VendorItemCode
{
    public int VendorId { get; set; }
    /// <summary>The code the vendor prints on their invoice lines.</summary>
    public required string Code { get; set; }
    public required string InternalItemNumber { get; set; }
}
