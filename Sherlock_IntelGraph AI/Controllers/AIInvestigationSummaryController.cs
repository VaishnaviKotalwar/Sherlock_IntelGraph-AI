using EvidenceRelationship.API.DTOs;
using EvidenceRelationship.API.Models;
using EvidenceRelationship.API.Repositories;
using EvidenceRelationship.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace EvidenceRelationship.API.Controllers;

public class AIInvestigationSummaryController : Controller
{
    private readonly ICaseRepository _caseRepository;
    private readonly IInvestigationAnalysisService _investigationAnalysisService;

    public AIInvestigationSummaryController(
        ICaseRepository caseRepository,
        IInvestigationAnalysisService investigationAnalysisService)
    {
        _caseRepository = caseRepository;
        _investigationAnalysisService = investigationAnalysisService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? query, CancellationToken cancellationToken)
    {
        ViewData["Title"] = "AI Investigation Summary";
        ViewData["ActivePage"] = "AiInvestigationSummary";
        ViewData["SearchQuery"] = query;

        if (string.IsNullOrWhiteSpace(query))
        {
            return View(new List<Case>());
        }

        var allCases = await _caseRepository.GetAllCasesWithRelatedDataAsync(cancellationToken);
        var term = query.Trim();

        var matches = allCases
            .Where(c =>
                c.CaseNumber.Contains(term, StringComparison.OrdinalIgnoreCase)
                || c.Title.Contains(term, StringComparison.OrdinalIgnoreCase)
                || c.CaseId.ToString().Contains(term, StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(c => c.OpenedOn)
            .ToList();

        return View(matches);
    }

    [HttpGet]
    public async Task<IActionResult> TimelineData([FromQuery] int[] caseIds, CancellationToken cancellationToken)
    {
        if (caseIds is null || caseIds.Length == 0)
        {
            return Json(Array.Empty<CaseTimelineItemDto>());
        }

        var selectedCaseIds = caseIds.Distinct().ToHashSet();
        var allCases = await _caseRepository.GetAllCasesWithRelatedDataAsync(cancellationToken);

        var timeline = allCases
            .Where(c => selectedCaseIds.Contains(c.CaseId))
            .OrderBy(c => c.OpenedOn)
            .Select(c => new CaseTimelineItemDto
            {
                CaseId = c.CaseId,
                CaseNumber = c.CaseNumber,
                CrimeDate = c.OpenedOn
            })
            .ToList();

        return Json(timeline);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int caseId, CancellationToken cancellationToken)
    {
        ViewData["Title"] = "AI Investigation Summary";
        ViewData["ActivePage"] = "AiInvestigationSummary";

        try
        {
            var sourceCase = await _caseRepository.GetCaseWithRelatedDataAsync(caseId, cancellationToken);
            if (sourceCase is null)
            {
                return NotFound();
            }

            var response = await _investigationAnalysisService.AnalyzeAsync(
                new InvestigationAnalysisRequest { CaseId = caseId },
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
                    RelationshipType = string.IsNullOrWhiteSpace(r.RelationshipType) ? "Unknown" : r.RelationshipType,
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
                OverallRisk = ResolveRisk(overallConfidence),
                OverallConfidence = overallConfidence,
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

    private sealed class CaseTimelineItemDto
    {
        public int CaseId { get; init; }
        public string CaseNumber { get; init; } = string.Empty;
        public DateTime CrimeDate { get; init; }
    }
}