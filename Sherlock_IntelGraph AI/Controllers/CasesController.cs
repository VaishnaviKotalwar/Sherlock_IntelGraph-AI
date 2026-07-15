using EvidenceRelationship.API.DTOs;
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
            var response = await _investigationAnalysisService.AnalyzeAsync(
                new InvestigationAnalysisRequest { CaseId = id },
                cancellationToken);

            return View(response);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }
}
