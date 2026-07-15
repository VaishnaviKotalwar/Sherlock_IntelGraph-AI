namespace EvidenceRelationship.API.DTOs;

public sealed class InvestigationAnalysisRequest
{
    public int CaseId { get; init; }
}

public sealed class RelationshipResultDto
{
    public int SourceCaseId { get; init; }
    public int TargetCaseId { get; init; }
    public string RelationshipType { get; init; } = string.Empty;
    public decimal ConfidenceScore { get; init; }
    public string Explanation { get; init; } = string.Empty;
    public string EvidenceSummary { get; init; } = string.Empty;
}

public sealed class InvestigationAnalysisResponse
{
    public int SourceCaseId { get; init; }
    public List<RelationshipResultDto> Relationships { get; init; } = [];
}
