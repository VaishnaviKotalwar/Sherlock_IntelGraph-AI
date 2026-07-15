using EvidenceRelationship.API.DTOs;
using EvidenceRelationship.API.Models;

namespace EvidenceRelationship.API.Services;

public sealed class RuleBasedRelationshipAnalyzer : IRuleBasedRelationshipAnalyzer
{
    public Task<IReadOnlyList<RelationshipResultDto>> AnalyzeAsync(
        Case sourceCase,
        IReadOnlyList<Case> candidateCases,
        CancellationToken cancellationToken)
    {
        var results = new List<RelationshipResultDto>();

        foreach (var candidateCase in candidateCases)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (candidateCase.CaseId == sourceCase.CaseId)
            {
                continue;
            }

            results.AddRange(CompareVehicles(sourceCase, candidateCase));
            results.AddRange(ComparePhones(sourceCase, candidateCase));
            results.AddRange(ComparePersons(sourceCase, candidateCase));
            results.AddRange(CompareWitnesses(sourceCase, candidateCase));
            results.AddRange(CompareLocations(sourceCase, candidateCase));
        }

        return Task.FromResult<IReadOnlyList<RelationshipResultDto>>(results);
    }

    private static IEnumerable<RelationshipResultDto> CompareVehicles(Case sourceCase, Case targetCase)
    {
        var sharedVehicleIds = sourceCase.CaseVehicles
            .Select(v => v.VehicleId)
            .Intersect(targetCase.CaseVehicles.Select(v => v.VehicleId))
            .ToList();

        if (sharedVehicleIds.Count == 0)
        {
            yield break;
        }

        yield return CreateResult(
            sourceCase,
            targetCase,
            relationshipType: "Same Vehicle",
            explanation: "Both cases are linked to one or more of the same vehicles.",
            evidenceSummary: $"Shared VehicleIds: {string.Join(", ", sharedVehicleIds)}",
            confidenceScore: CalculateConfidence(
                sourceCase.CaseVehicles.Where(v => sharedVehicleIds.Contains(v.VehicleId)).Select(v => v.ConfidenceScore),
                targetCase.CaseVehicles.Where(v => sharedVehicleIds.Contains(v.VehicleId)).Select(v => v.ConfidenceScore)));
    }

    private static IEnumerable<RelationshipResultDto> ComparePhones(Case sourceCase, Case targetCase)
    {
        var sharedPhoneIds = sourceCase.CasePhones
            .Select(p => p.PhoneId)
            .Intersect(targetCase.CasePhones.Select(p => p.PhoneId))
            .ToList();

        if (sharedPhoneIds.Count == 0)
        {
            yield break;
        }

        yield return CreateResult(
            sourceCase,
            targetCase,
            relationshipType: "Same Phone",
            explanation: "Both cases are associated with one or more of the same phone records.",
            evidenceSummary: $"Shared PhoneIds: {string.Join(", ", sharedPhoneIds)}",
            confidenceScore: CalculateConfidence(
                sourceCase.CasePhones.Where(p => sharedPhoneIds.Contains(p.PhoneId)).Select(p => p.ConfidenceScore),
                targetCase.CasePhones.Where(p => sharedPhoneIds.Contains(p.PhoneId)).Select(p => p.ConfidenceScore)));
    }

    private static IEnumerable<RelationshipResultDto> ComparePersons(Case sourceCase, Case targetCase)
    {
        var sharedPersonIds = sourceCase.CasePersons
            .Select(p => p.PersonId)
            .Intersect(targetCase.CasePersons.Select(p => p.PersonId))
            .ToList();

        if (sharedPersonIds.Count == 0)
        {
            yield break;
        }

        yield return CreateResult(
            sourceCase,
            targetCase,
            relationshipType: "Same Person",
            explanation: "Both investigations reference one or more of the same individuals.",
            evidenceSummary: $"Shared PersonIds: {string.Join(", ", sharedPersonIds)}",
            confidenceScore: CalculateConfidence(
                sourceCase.CasePersons.Where(p => sharedPersonIds.Contains(p.PersonId)).Select(p => p.ConfidenceScore),
                targetCase.CasePersons.Where(p => sharedPersonIds.Contains(p.PersonId)).Select(p => p.ConfidenceScore)));
    }

    private static IEnumerable<RelationshipResultDto> CompareWitnesses(Case sourceCase, Case targetCase)
    {
        var sourceWitnessIds = sourceCase.CasePersons
            .Where(p => IsWitnessRole(p.CaseRole))
            .Select(p => p.PersonId);

        var targetWitnessIds = targetCase.CasePersons
            .Where(p => IsWitnessRole(p.CaseRole))
            .Select(p => p.PersonId);

        var sharedWitnessIds = sourceWitnessIds
            .Intersect(targetWitnessIds)
            .ToList();

        if (sharedWitnessIds.Count == 0)
        {
            yield break;
        }

        yield return CreateResult(
            sourceCase,
            targetCase,
            relationshipType: "Same Witness",
            explanation: "At least one witness is common across both cases.",
            evidenceSummary: $"Shared Witness PersonIds: {string.Join(", ", sharedWitnessIds)}",
            confidenceScore: CalculateConfidence(
                sourceCase.CasePersons.Where(p => sharedWitnessIds.Contains(p.PersonId)).Select(p => p.ConfidenceScore),
                targetCase.CasePersons.Where(p => sharedWitnessIds.Contains(p.PersonId)).Select(p => p.ConfidenceScore)));
    }

    private static IEnumerable<RelationshipResultDto> CompareLocations(Case sourceCase, Case targetCase)
    {
        var sharedLocationIds = sourceCase.CaseLocations
            .Select(l => l.LocationId)
            .Intersect(targetCase.CaseLocations.Select(l => l.LocationId))
            .ToList();

        if (sharedLocationIds.Count == 0)
        {
            yield break;
        }

        yield return CreateResult(
            sourceCase,
            targetCase,
            relationshipType: "Same Location",
            explanation: "Both cases are connected to one or more of the same locations.",
            evidenceSummary: $"Shared LocationIds: {string.Join(", ", sharedLocationIds)}",
            confidenceScore: CalculateConfidence(
                sourceCase.CaseLocations.Where(l => sharedLocationIds.Contains(l.LocationId)).Select(l => l.ConfidenceScore),
                targetCase.CaseLocations.Where(l => sharedLocationIds.Contains(l.LocationId)).Select(l => l.ConfidenceScore)));
    }

    private static RelationshipResultDto CreateResult(
        Case sourceCase,
        Case targetCase,
        string relationshipType,
        string explanation,
        string evidenceSummary,
        decimal confidenceScore)
    {
        return new RelationshipResultDto
        {
            SourceCaseId = sourceCase.CaseId,
            TargetCaseId = targetCase.CaseId,
            RelationshipType = relationshipType,
            ConfidenceScore = confidenceScore,
            Explanation = explanation,
            EvidenceSummary = evidenceSummary
        };
    }

    private static decimal CalculateConfidence(IEnumerable<decimal> sourceScores, IEnumerable<decimal> targetScores)
    {
        var scores = sourceScores.Concat(targetScores).ToList();
        if (scores.Count == 0)
        {
            return 0m;
        }

        return Math.Round(scores.Average(), 2, MidpointRounding.AwayFromZero);
    }

    private static bool IsWitnessRole(string? caseRole)
    {
        return string.Equals(caseRole, "Witness", StringComparison.OrdinalIgnoreCase);
    }
}
