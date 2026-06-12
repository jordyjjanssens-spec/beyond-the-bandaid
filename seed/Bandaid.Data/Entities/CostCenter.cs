namespace Bandaid.Data.Entities;

public class CostCenter
{
    /// <summary>e.g. "CC-100". Primary key.</summary>
    public required string Code { get; set; }
    public required string Name { get; set; }
}
