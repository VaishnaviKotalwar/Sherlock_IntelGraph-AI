namespace EvidenceRelationship.API.DTOs;

public sealed class CaseGridDto
{
    public int CaseId { get; init; }
    public string CaseNumber { get; init; } = string.Empty;
    public string Title { get; init; } = string.Empty;
    public string? Status { get; init; }
    public DateTime OpenedOn { get; init; }
    public DateTime? ClosedOn { get; init; }
}
