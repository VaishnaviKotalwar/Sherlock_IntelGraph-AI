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
        var investigationCase = await _caseRepository.GetGraphDataAsync(caseId, cancellationToken);
        if (investigationCase is null)
        {
            return NotFound();
        }

        var response = _graphService.BuildGraph(
            investigationCase,
            investigationCase.CasePersons.Select(cp => cp.Person).ToList(),
            investigationCase.CaseVehicles.Select(cv => cv.Vehicle).ToList(),
            investigationCase.CasePhones.Select(cp => cp.Phone).ToList(),
            investigationCase.CaseLocations.Select(cl => cl.Location).ToList(),
            investigationCase.Relationships.ToList());

        return Json(response);
    }
}
