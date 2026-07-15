using EvidenceRelationship.API.DTOs;
using EvidenceRelationship.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace EvidenceRelationship.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InvestigationsController : ControllerBase
{
    private readonly IInvestigationAnalysisService _investigationAnalysisService;

    public InvestigationsController(IInvestigationAnalysisService investigationAnalysisService)
    {
        _investigationAnalysisService = investigationAnalysisService;
    }

    [HttpPost("{caseId:int}/analyze")]
    public async Task<ActionResult<InvestigationAnalysisResponse>> AnalyzeCase(
        int caseId,
        CancellationToken cancellationToken)
    {
        var request = new InvestigationAnalysisRequest
        {
            CaseId = caseId
        };

        var response = await _investigationAnalysisService.AnalyzeAsync(request, cancellationToken);
        return Ok(response);
    }
}
