using EvidenceRelationship.API.DTOs;
using EvidenceRelationship.API.Repositories;
using EvidenceRelationship.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace EvidenceRelationship.API.Controllers;

public class RelationshipGraphController : Controller
{
    private readonly ICaseRepository _caseRepository;
    private readonly GraphService _graphService;

    public RelationshipGraphController(ICaseRepository caseRepository, GraphService graphService)
    {
        _caseRepository = caseRepository;
        _graphService = graphService;
    }

    [HttpGet]
    public IActionResult Index()
    {
        ViewData["Title"] = "Relationship Graph";
        ViewData["ActivePage"] = "RelationshipGraph";

        return View();
    }

    [HttpGet]
    public async Task<ActionResult<GraphResponseDto>> LoadGraph(int caseId, CancellationToken cancellationToken)
    {
        var cases = await _caseRepository.GetAllCasesWithRelatedDataAsync(cancellationToken);
        if (!cases.Any(c => c.CaseId == caseId))
        {
            return NotFound();
        }

        var response = _graphService.BuildGraph(caseId, cases);

        return Json(response);
    }
}
