using EvidenceRelationship.API.DTOs;

namespace EvidenceRelationship.API.Services;

public interface IRelationshipMerger
{
    IReadOnlyList<RelationshipResultDto> Merge(
        IReadOnlyList<RelationshipResultDto> ruleBasedResults,
        IReadOnlyList<RelationshipResultDto> aiResults);
}
