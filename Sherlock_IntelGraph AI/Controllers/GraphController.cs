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

        return Ok(response);
    }
}
