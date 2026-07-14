using EvidenceRelationship.API.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace EvidenceRelationship.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LookupsController : ControllerBase
{
    [HttpGet("crime-types")]
    public ActionResult<IReadOnlyList<LookupItemDto>> GetCrimeTypes()
    {
        IReadOnlyList<LookupItemDto> crimeTypes =
        [
            new() { Value = "Burglary", Label = "Burglary" },
            new() { Value = "Theft", Label = "Theft" },
            new() { Value = "Fraud", Label = "Fraud" },
            new() { Value = "Narcotics", Label = "Narcotics" },
            new() { Value = "Arson", Label = "Arson" },
            new() { Value = "Robbery", Label = "Robbery" },
            new() { Value = "Extortion", Label = "Extortion" },
            new() { Value = "Cargo Diversion", Label = "Cargo Diversion" }
        ];

        return Ok(crimeTypes);
    }

    [HttpGet("case-statuses")]
    public ActionResult<IReadOnlyList<LookupItemDto>> GetCaseStatuses()
    {
        IReadOnlyList<LookupItemDto> statuses =
        [
            new() { Value = "Open", Label = "Open" },
            new() { Value = "InProgress", Label = "In Progress" },
            new() { Value = "Pending", Label = "Pending" },
            new() { Value = "Closed", Label = "Closed" },
            new() { Value = "Archived", Label = "Archived" }
        ];

        return Ok(statuses);
    }
}
