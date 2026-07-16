using EvidenceRelationship.API.DTOs;
using EvidenceRelationship.API.Models;
using EvidenceRelationship.API.Repositories;
using EvidenceRelationship.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace EvidenceRelationship.API.Controllers;

public class CasesController : Controller
{
    private readonly ICaseRepository _caseRepository;
    private readonly IInvestigationAnalysisService _investigationAnalysisService;

    public CasesController(ICaseRepository caseRepository, IInvestigationAnalysisService investigationAnalysisService)
    {
        _caseRepository = caseRepository;
        _investigationAnalysisService = investigationAnalysisService;
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        ViewData["Title"] = "Cases";
        ViewData["ActivePage"] = "Cases";

        var cases = await _caseRepository.GetAllCasesWithRelatedDataAsync(cancellationToken);
        var model = cases.OrderByDescending(c => c.OpenedOn).ToList();

        return View(model);
    }

    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
    {
        ViewData["Title"] = "Case Details";
        ViewData["ActivePage"] = "Cases";

        var investigationCase = await _caseRepository.GetCaseWithRelatedDataAsync(id, cancellationToken);
        if (investigationCase is null)
        {
            return NotFound();
        }

        return View(investigationCase);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Analyze(int id, CancellationToken cancellationToken)
    {
        ViewData["Title"] = "AI Investigation Analysis";
        ViewData["ActivePage"] = "AiSummary";

        try
        {
            var sourceCase = await _caseRepository.GetCaseWithRelatedDataAsync(id, cancellationToken);
            if (sourceCase is null)
            {
                return NotFound();
            }

            var response = await _investigationAnalysisService.AnalyzeAsync(
                new InvestigationAnalysisRequest { CaseId = id },
                cancellationToken);

            var allCases = await _caseRepository.GetAllCasesWithRelatedDataAsync(cancellationToken);
            var caseMap = allCases.ToDictionary(c => c.CaseId);

            var connectedCases = response.Relationships
                .OrderByDescending(r => r.ConfidenceScore)
                .Select(r => new ConnectedCaseSummaryDto
                {
                    TargetCaseId = r.TargetCaseId,
                    CaseNumber = caseMap.TryGetValue(r.TargetCaseId, out var relatedCase)
                        ? relatedCase.CaseNumber
                        : $"Case {r.TargetCaseId}",
                    ConfidenceScore = r.ConfidenceScore,
                    Reason = BuildReason(r)
                })
                .ToList();

            var evidenceUsed = BuildEvidenceUsed(response.Relationships);
            var overallConfidence = connectedCases.Count > 0
                ? Math.Round(connectedCases.Average(c => c.ConfidenceScore), 2)
                : 0m;

            var model = new InvestigationSummaryViewModel
            {
                SourceCaseId = sourceCase.CaseId,
                CaseNumber = sourceCase.CaseNumber,
                Status = string.IsNullOrWhiteSpace(sourceCase.Status) ? "Unknown" : sourceCase.Status,
                Officer = ResolveOfficer(sourceCase),
                OverallConfidence = overallConfidence,
                OverallRisk = ResolveRisk(overallConfidence),
                AiSummary = BuildAiSummary(sourceCase.CaseNumber, connectedCases),
                EvidenceUsed = evidenceUsed,
                ConnectedCases = connectedCases,
                SuggestedNextActions = BuildSuggestedActions(evidenceUsed)
            };

            return View(model);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    private static string ResolveOfficer(Case sourceCase)
    {
        var officerLink = sourceCase.CasePersons
            .FirstOrDefault(cp => cp.CaseRole.Equals("Officer", StringComparison.OrdinalIgnoreCase)
                || cp.CaseRole.Equals("Investigator", StringComparison.OrdinalIgnoreCase)
                || cp.CaseRole.Equals("Detective", StringComparison.OrdinalIgnoreCase));

        var person = officerLink?.Person ?? sourceCase.CasePersons.FirstOrDefault()?.Person;
        if (person is null)
        {
            return "Unassigned";
        }

        var fullName = $"{person.FirstName} {person.LastName}".Trim();
        return string.IsNullOrWhiteSpace(fullName) ? "Unassigned" : fullName;
    }

    private static string ResolveRisk(decimal confidence)
    {
        if (confidence >= 90m)
        {
            return "HIGH";
        }

        if (confidence >= 70m)
        {
            return "MEDIUM";
        }

        return "LOW";
    }

    private static string BuildAiSummary(string caseNumber, IReadOnlyList<ConnectedCaseSummaryDto> connectedCases)
    {
        if (connectedCases.Count == 0)
        {
            return $"Case {caseNumber} currently has no strong AI-linked cases based on available evidence.";
        }

        var topCaseNumbers = connectedCases
            .Take(2)
            .Select(c => c.CaseNumber)
            .ToList();

        var formattedCases = string.Join(" and ", topCaseNumbers);

        return $"Case {caseNumber} shares multiple investigative characteristics with {formattedCases}. Strong evidence indicates potential common actors and methods.";
    }

    private static List<string> BuildEvidenceUsed(IReadOnlyList<RelationshipResultDto> relationships)
    {
        var evidence = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var relationship in relationships)
        {
            var text = $"{relationship.RelationshipType} {relationship.Explanation} {relationship.EvidenceSummary}";

            if (text.Contains("vehicle", StringComparison.OrdinalIgnoreCase))
            {
                evidence.Add("Same Vehicle");
            }

            if (text.Contains("phone", StringComparison.OrdinalIgnoreCase))
            {
                evidence.Add("Same Phone");
            }

            if (text.Contains("witness", StringComparison.OrdinalIgnoreCase))
            {
                evidence.Add("Common Witness");
            }

            if (text.Contains("similar mo", StringComparison.OrdinalIgnoreCase)
                || text.Contains("modus operandi", StringComparison.OrdinalIgnoreCase)
                || text.Contains("mo", StringComparison.OrdinalIgnoreCase))
            {
                evidence.Add("Similar MO");
            }
        }

        if (evidence.Count == 0)
        {
            evidence.Add("Pattern Similarity");
        }

        return evidence.ToList();
    }

    private static string BuildReason(RelationshipResultDto relationship)
    {
        if (!string.IsNullOrWhiteSpace(relationship.Explanation))
        {
            return relationship.Explanation;
        }

        if (!string.IsNullOrWhiteSpace(relationship.EvidenceSummary))
        {
            return relationship.EvidenceSummary;
        }

        return relationship.RelationshipType;
    }

    private static List<string> BuildSuggestedActions(IReadOnlyList<string> evidenceUsed)
    {
        var actions = new List<string>();

        if (evidenceUsed.Contains("Common Witness", StringComparer.OrdinalIgnoreCase))
        {
            actions.Add("Interview common witness.");
        }

        if (evidenceUsed.Contains("Same Vehicle", StringComparer.OrdinalIgnoreCase))
        {
            actions.Add("Review CCTV footage around repeated vehicle sightings.");
        }

        if (evidenceUsed.Contains("Same Phone", StringComparer.OrdinalIgnoreCase))
        {
            actions.Add("Cross-check phone records for recurring contact patterns.");
        }

        if (evidenceUsed.Contains("Similar MO", StringComparer.OrdinalIgnoreCase))
        {
            actions.Add("Coordinate with MO analysis desk for linked-incident brief.");
        }

        if (actions.Count == 0)
        {
            actions.Add("Prioritize manual review of linked case evidence.");
        }

        return actions;
    }
}
