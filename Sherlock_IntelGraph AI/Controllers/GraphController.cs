using EvidenceRelationship.API.DTOs;
using EvidenceRelationship.API.Repositories;
using EvidenceRelationship.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace EvidenceRelationship.API.Controllers;

[ApiController]
[Route("api/investigations")]
public class GraphController : ControllerBase
{
    private readonly ICaseRepository _caseRepository;
    private readonly GraphService _graphService;

    public GraphController(ICaseRepository caseRepository, GraphService graphService)
    {
        _caseRepository = caseRepository;
        _graphService = graphService;
    }

    [HttpGet("{caseId:int}/graph")]
    public async Task<ActionResult<GraphResponseDto>> GetGraph(int caseId, CancellationToken cancellationToken)
    {
        var allCases = await _caseRepository.GetAllCasesWithRelatedDataAsync(cancellationToken);
        var selectedCase = allCases.SingleOrDefault(c => c.CaseId == caseId);
        if (selectedCase is null)
        {
            return NotFound();
        }

        var relatedCaseIds = new HashSet<int> { selectedCase.CaseId };

        foreach (var relationship in selectedCase.Relationships)
        {
            if (TryExtractTargetCaseId(relationship.Description, out var targetCaseId))
            {
                relatedCaseIds.Add(targetCaseId);
            }
        }

        var graphCases = allCases
            .Where(c => relatedCaseIds.Contains(c.CaseId))
            .ToList();

        var response = _graphService.BuildGraph(caseId, graphCases);

        return Ok(response);
    }

    private static bool TryExtractTargetCaseId(string? description, out int caseId)
    {
        caseId = 0;
        if (string.IsNullOrWhiteSpace(description))
        {
            return false;
        }

        const string marker = "TargetCaseId=";
        var markerIndex = description.IndexOf(marker, StringComparison.OrdinalIgnoreCase);
        if (markerIndex < 0)
        {
            return false;
        }

        var start = markerIndex + marker.Length;
        var end = start;
        while (end < description.Length && char.IsDigit(description[end]))
        {
            end++;
        }

        if (end == start)
        {
            return false;
        }

        return int.TryParse(description[start..end], out caseId) && caseId > 0;
    }
}
