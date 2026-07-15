using EvidenceRelationship.API.Models;
using EvidenceRelationship.API.DTOs;

namespace EvidenceRelationship.API.Services;

public interface IRuleBasedRelationshipAnalyzer
{
    Task<IReadOnlyList<RelationshipResultDto>> AnalyzeAsync(
        Case sourceCase,
        IReadOnlyList<Case> candidateCases,
        CancellationToken cancellationToken);
}
