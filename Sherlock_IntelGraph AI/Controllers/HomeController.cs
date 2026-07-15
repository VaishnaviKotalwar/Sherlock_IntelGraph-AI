using EvidenceRelationship.API.Repositories;
using Microsoft.AspNetCore.Mvc;
using Sherlock_IntelGraph_AI.Models;
using System.Diagnostics;

namespace Sherlock_IntelGraph_AI.Controllers
{
    public class HomeController : Controller
    {
        private readonly ICaseRepository _caseRepository;

        public HomeController(ICaseRepository caseRepository)
        {
            _caseRepository = caseRepository;
        }

        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var cases = await _caseRepository.GetAllCasesWithRelatedDataAsync(cancellationToken);
            var model = cases.OrderByDescending(c => c.OpenedOn).ToList();

            return View(model);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
