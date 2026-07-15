using EvidenceRelationship.API.DTOs;
using EvidenceRelationship.API.Models;
using EvidenceRelationship.API.Repositories;

namespace EvidenceRelationship.API.Services;

public sealed class InvestigationAnalysisService : IInvestigationAnalysisService
{
    private readonly ICaseRepository _caseRepository;
    private readonly IRuleBasedRelationshipAnalyzer _ruleBasedAnalyzer;
    private readonly IAIRelationshipAnalyzer _aiAnalyzer;
    private readonly IRelationshipMerger _relationshipMerger;

    public InvestigationAnalysisService(
        ICaseRepository caseRepository,
        IRuleBasedRelationshipAnalyzer ruleBasedAnalyzer,
        IAIRelationshipAnalyzer aiAnalyzer,
        IRelationshipMerger relationshipMerger)
    {
        _caseRepository = caseRepository;
        _ruleBasedAnalyzer = ruleBasedAnalyzer;
        _aiAnalyzer = aiAnalyzer;
        _relationshipMerger = relationshipMerger;
    }

    public async Task<InvestigationAnalysisResponse> AnalyzeAsync(
        InvestigationAnalysisRequest request,
        CancellationToken cancellationToken)
    {
        var cases = await _caseRepository.GetAllCasesWithRelatedDataAsync(cancellationToken);
        var sourceCase = cases.SingleOrDefault(c => c.CaseId == request.CaseId)
            ?? throw new KeyNotFoundException($"Case {request.CaseId} was not found.");

        var relatedCases = cases.Where(c => c.CaseId != sourceCase.CaseId).ToList();
        var allResults = new List<RelationshipResultDto>();

        foreach (var targetCase in relatedCases)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var candidates = new List<Case> { targetCase };
            var ruleResults = await _ruleBasedAnalyzer.AnalyzeAsync(sourceCase, candidates, cancellationToken);
            var aiResults = await _aiAnalyzer.AnalyzeAsync(sourceCase, candidates, cancellationToken);

            var mergedForTargetCase = _relationshipMerger.Merge(ruleResults, aiResults);
            allResults.AddRange(mergedForTargetCase);
        }

        var merged = _relationshipMerger.Merge(allResults, Array.Empty<RelationshipResultDto>());
        await SaveRelationshipsAsync(sourceCase, cases, merged, cancellationToken);

        return new InvestigationAnalysisResponse
        {
            SourceCaseId = sourceCase.CaseId,
            Relationships = merged.ToList()
        };
    }

    private async Task SaveRelationshipsAsync(
        Case sourceCase,
        IReadOnlyList<Case> cases,
        IReadOnlyList<RelationshipResultDto> mergedResults,
        CancellationToken cancellationToken)
    {
        var casesById = cases.ToDictionary(c => c.CaseId);
        var entities = new List<Relationship>();

        foreach (var result in mergedResults)
        {
            if (!casesById.TryGetValue(result.TargetCaseId, out var targetCase))
            {
                continue;
            }

            var entity = MapToRelationshipEntity(sourceCase, targetCase, result);
            if (entity is null)
            {
                continue;
            }

            entities.Add(entity);
        }

        await _caseRepository.SaveRelationshipsAsync(sourceCase.CaseId, entities, cancellationToken);
    }

    private static Relationship? MapToRelationshipEntity(Case sourceCase, Case targetCase, RelationshipResultDto result)
    {
        var relationship = new Relationship
        {
            CaseId = sourceCase.CaseId,
            RelationshipType = Truncate(result.RelationshipType, 50),
            ConfidenceScore = result.ConfidenceScore,
            Description = Truncate($"[Analysis] TargetCaseId={targetCase.CaseId}; {result.Explanation} | {result.EvidenceSummary}", 500),
            DetectedOn = DateTime.UtcNow
        };

        ApplyAnchors(sourceCase, targetCase, result.RelationshipType, relationship);

        if (!HasSourceAnchor(relationship) || !HasTargetAnchor(relationship))
        {
            return null;
        }

        return relationship;
    }

    private static void ApplyAnchors(Case sourceCase, Case targetCase, string relationshipType, Relationship relationship)
    {
        var type = relationshipType ?? string.Empty;

        if (type.Contains("Vehicle", StringComparison.OrdinalIgnoreCase))
        {
            relationship.SourceVehicleId = sourceCase.CaseVehicles.FirstOrDefault()?.VehicleId;
            relationship.TargetVehicleId = targetCase.CaseVehicles.FirstOrDefault()?.VehicleId;
        }
        else if (type.Contains("Phone", StringComparison.OrdinalIgnoreCase))
        {
            relationship.SourcePhoneId = sourceCase.CasePhones.FirstOrDefault()?.PhoneId;
            relationship.TargetPhoneId = targetCase.CasePhones.FirstOrDefault()?.PhoneId;
        }
        else if (type.Contains("Person", StringComparison.OrdinalIgnoreCase) ||
                 type.Contains("Witness", StringComparison.OrdinalIgnoreCase))
        {
            relationship.SourcePersonId = sourceCase.CasePersons.FirstOrDefault()?.PersonId;
            relationship.TargetPersonId = targetCase.CasePersons.FirstOrDefault()?.PersonId;
        }
        else if (type.Contains("Location", StringComparison.OrdinalIgnoreCase))
        {
            relationship.SourceLocationId = sourceCase.CaseLocations.FirstOrDefault()?.LocationId;
            relationship.TargetLocationId = targetCase.CaseLocations.FirstOrDefault()?.LocationId;
        }

        relationship.SourcePersonId ??= sourceCase.CasePersons.FirstOrDefault()?.PersonId;
        relationship.SourceVehicleId ??= sourceCase.CaseVehicles.FirstOrDefault()?.VehicleId;
        relationship.SourcePhoneId ??= sourceCase.CasePhones.FirstOrDefault()?.PhoneId;
        relationship.SourceLocationId ??= sourceCase.CaseLocations.FirstOrDefault()?.LocationId;

        relationship.TargetPersonId ??= targetCase.CasePersons.FirstOrDefault()?.PersonId;
        relationship.TargetVehicleId ??= targetCase.CaseVehicles.FirstOrDefault()?.VehicleId;
        relationship.TargetPhoneId ??= targetCase.CasePhones.FirstOrDefault()?.PhoneId;
        relationship.TargetLocationId ??= targetCase.CaseLocations.FirstOrDefault()?.LocationId;
    }

    private static bool HasSourceAnchor(Relationship relationship)
    {
        return relationship.SourcePersonId.HasValue ||
               relationship.SourceVehicleId.HasValue ||
               relationship.SourcePhoneId.HasValue ||
               relationship.SourceLocationId.HasValue;
    }

    private static bool HasTargetAnchor(Relationship relationship)
    {
        return relationship.TargetPersonId.HasValue ||
               relationship.TargetVehicleId.HasValue ||
               relationship.TargetPhoneId.HasValue ||
               relationship.TargetLocationId.HasValue;
    }

    private static string Truncate(string? value, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return string.Empty;
        }

        return value.Length <= maxLength ? value : value[..maxLength];
    }
}
