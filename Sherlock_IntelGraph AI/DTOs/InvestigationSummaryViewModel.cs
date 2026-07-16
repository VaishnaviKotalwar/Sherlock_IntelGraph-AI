namespace EvidenceRelationship.API.DTOs;

public sealed class ConnectedCaseSummaryDto
{
    public int TargetCaseId { get; init; }
    public string CaseNumber { get; init; } = string.Empty;
    public string RelationshipType { get; init; } = string.Empty;
    public decimal ConfidenceScore { get; init; }
    public string Reason { get; init; } = string.Empty;
}

public sealed class InvestigationSummaryViewModel
{
    public int SourceCaseId { get; init; }
    public string CaseNumber { get; init; } = string.Empty;
    public string Status { get; init; } = string.Empty;
    public string Officer { get; init; } = string.Empty;
    public string OverallRisk { get; init; } = "LOW";
    public decimal OverallConfidence { get; init; }
    public string AiSummary { get; init; } = string.Empty;
    public List<string> EvidenceUsed { get; init; } = [];
    public List<ConnectedCaseSummaryDto> ConnectedCases { get; init; } = [];
    public List<string> SuggestedNextActions { get; init; } = [];
}