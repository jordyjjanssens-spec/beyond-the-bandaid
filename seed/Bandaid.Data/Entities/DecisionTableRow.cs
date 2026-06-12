namespace Bandaid.Data.Entities;

/// <summary>One row of a decision table (DT1-DT3), stored as data — not code.
/// Initial generic shape per the functional spec; refined during Act 1.
///
/// DT1 (cost center):      Key1 = item category, Key2 = ordering department → Output = cost center code.
/// DT2 (tax code):         Key1 = item category, Key2 = vendor country      → Output = tax code.
/// DT3 (approval routing): MinLineValue/MaxLineValue/MaxPriceDeviationPct   → Output = route
///                         (AUTO_APPROVE | TEAM_MANAGER | SENIOR_MANAGER | EXCEPTION).
/// Rows are evaluated in RowOrder; first match wins.</summary>
public class DecisionTableRow
{
    public int Id { get; set; }
    /// <summary>"DT1", "DT2" or "DT3".</summary>
    public required string TableCode { get; set; }
    public int RowOrder { get; set; }
    public string? Key1 { get; set; }
    public string? Key2 { get; set; }
    public decimal? MinLineValue { get; set; }
    public decimal? MaxLineValue { get; set; }
    public decimal? MaxPriceDeviationPct { get; set; }
    public required string Output { get; set; }
}
