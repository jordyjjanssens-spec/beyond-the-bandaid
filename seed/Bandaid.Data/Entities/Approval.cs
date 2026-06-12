namespace Bandaid.Data.Entities;

/// <summary>Audit record of an approval decision: who, when, what, verdict.
/// Lives in the LedgerMaster database for now (system of record for orders);
/// may move to the process layer when Act 3 introduces the approval service.</summary>
public class Approval
{
    public int Id { get; set; }
    /// <summary>What was approved, e.g. "INV-2026-0042 / line 3".</summary>
    public required string Reference { get; set; }
    public required string Approver { get; set; }
    /// <summary>TEAM_MANAGER | SENIOR_MANAGER.</summary>
    public required string Role { get; set; }
    public DateTime DecidedUtc { get; set; }
    /// <summary>APPROVED | REJECTED.</summary>
    public required string Verdict { get; set; }
    public string? Comment { get; set; }
}
