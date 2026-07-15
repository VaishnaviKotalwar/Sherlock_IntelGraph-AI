using EvidenceRelationship.API.DTOs;

namespace EvidenceRelationship.API.Services;

public sealed class RelationshipMerger : IRelationshipMerger
{
    public IReadOnlyList<RelationshipResultDto> Merge(
        IReadOnlyList<RelationshipResultDto> ruleBasedResults,
        IReadOnlyList<RelationshipResultDto> aiResults)
    {
        var merged = ruleBasedResults
            .Concat(aiResults)
            .GroupBy(r => new
            {
                r.SourceCaseId,
                r.TargetCaseId,
                RelationshipType = (r.RelationshipType ?? string.Empty).Trim().ToUpperInvariant()
            })
            .Select(group => group
                .OrderByDescending(r => r.ConfidenceScore)
                .ThenByDescending(r => r.Explanation?.Length ?? 0)
                .First())
            .OrderByDescending(r => r.ConfidenceScore)
            .ToList();

        return merged;
    }
}
