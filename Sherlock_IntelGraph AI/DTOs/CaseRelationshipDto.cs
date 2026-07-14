namespace EvidenceRelationship.API.DTOs;

public sealed class CaseRelationshipDto
{
    public int RelationshipId { get; init; }
    public string RelationshipType { get; init; } = string.Empty;
    public decimal? ConfidenceScore { get; init; }
    public string? Explanation { get; init; }
    public DateTime DetectedOn { get; init; }
    public int? SourcePersonId { get; init; }
    public int? SourceVehicleId { get; init; }
    public int? SourcePhoneId { get; init; }
    public int? SourceLocationId { get; init; }
    public int? TargetPersonId { get; init; }
    public int? TargetVehicleId { get; init; }
    public int? TargetPhoneId { get; init; }
    public int? TargetLocationId { get; init; }
}
