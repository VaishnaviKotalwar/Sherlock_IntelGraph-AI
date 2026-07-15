using EvidenceRelationship.API.Data;
using EvidenceRelationship.API.DTOs;
using EvidenceRelationship.API.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EvidenceRelationship.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CasesController : ControllerBase
{
    private readonly EvidenceDbContext _dbContext;
    private readonly ICaseRepository _caseRepository;

    public CasesController(EvidenceDbContext dbContext, ICaseRepository caseRepository)
    {
        _dbContext = dbContext;
        _caseRepository = caseRepository;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CaseGridDto>>> GetCases(CancellationToken cancellationToken)
    {
        var cases = await _dbContext.Cases
            .AsNoTracking()
            .OrderByDescending(c => c.OpenedOn)
            .Select(c => new CaseGridDto
            {
                CaseId = c.CaseId,
                CaseNumber = c.CaseNumber,
                Title = c.Title,
                Status = c.Status,
                OpenedOn = c.OpenedOn,
                ClosedOn = c.ClosedOn
            })
            .ToListAsync(cancellationToken);

        return Ok(cases);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CaseDetailsDto>> GetCaseById(int id, CancellationToken cancellationToken)
    {
        var caseDetails = await _caseRepository.GetCaseWithDetailsAsync(id, cancellationToken);

        if (caseDetails is null)
        {
            return NotFound();
        }

        var result = new CaseDetailsDto
        {
            CaseId = caseDetails.CaseId,
            CaseNumber = caseDetails.CaseNumber,
            Title = caseDetails.Title,
            Description = caseDetails.Description,
            Status = caseDetails.Status,
            OpenedOn = caseDetails.OpenedOn,
            ClosedOn = caseDetails.ClosedOn,
            Persons = caseDetails.CasePersons
                .OrderBy(cp => cp.Person.LastName)
                .ThenBy(cp => cp.Person.FirstName)
                .Select(cp => new CasePersonDto
                {
                    CaseId = cp.CaseId,
                    PersonId = cp.PersonId,
                    CaseRole = cp.CaseRole,
                    ConfidenceScore = cp.ConfidenceScore,
                    FirstName = cp.Person.FirstName,
                    LastName = cp.Person.LastName,
                    Alias = cp.Person.Alias,
                    DateOfBirth = cp.Person.DateOfBirth,
                    GovernmentId = cp.Person.GovernmentId,
                    IsPersonOfInterest = cp.Person.IsPersonOfInterest
                })
                .ToList(),
            Vehicles = caseDetails.CaseVehicles
                .OrderBy(cv => cv.Vehicle.PlateNumber)
                .Select(cv => new CaseVehicleDto
                {
                    CaseId = cv.CaseId,
                    VehicleId = cv.VehicleId,
                    CaseRole = cv.CaseRole,
                    ConfidenceScore = cv.ConfidenceScore,
                    PlateNumber = cv.Vehicle.PlateNumber,
                    Vin = cv.Vehicle.Vin,
                    Make = cv.Vehicle.Make,
                    Model = cv.Vehicle.Model,
                    Color = cv.Vehicle.Color,
                    Year = cv.Vehicle.Year,
                    IsStolen = cv.Vehicle.IsStolen
                })
                .ToList(),
            Phones = caseDetails.CasePhones
                .OrderBy(cp => cp.Phone.PhoneNumber)
                .Select(cp => new CasePhoneDto
                {
                    CaseId = cp.CaseId,
                    PhoneId = cp.PhoneId,
                    CaseRole = cp.CaseRole,
                    ConfidenceScore = cp.ConfidenceScore,
                    PhoneNumber = cp.Phone.PhoneNumber,
                    Imei = cp.Phone.Imei,
                    Imsi = cp.Phone.Imsi,
                    Carrier = cp.Phone.Carrier,
                    IsBurner = cp.Phone.IsBurner
                })
                .ToList(),
            Locations = caseDetails.CaseLocations
                .OrderBy(cl => cl.Location.ObservedAt)
                .Select(cl => new CaseLocationDto
                {
                    CaseId = cl.CaseId,
                    LocationId = cl.LocationId,
                    CaseRole = cl.CaseRole,
                    ConfidenceScore = cl.ConfidenceScore,
                    Name = cl.Location.Name,
                    Address = cl.Location.Address,
                    Latitude = cl.Location.Latitude,
                    Longitude = cl.Location.Longitude,
                    ObservedAt = cl.Location.ObservedAt
                })
                .ToList(),
            Evidence = caseDetails.Relationships
                .OrderByDescending(r => r.DetectedOn)
                .Select(r => new EvidenceDto
                {
                    RelationshipId = r.RelationshipId,
                    RelationshipType = r.RelationshipType,
                    Description = r.Description,
                    ConfidenceScore = r.ConfidenceScore,
                    DetectedOn = r.DetectedOn,
                    SourcePersonId = r.SourcePersonId,
                    SourceVehicleId = r.SourceVehicleId,
                    SourcePhoneId = r.SourcePhoneId,
                    SourceLocationId = r.SourceLocationId,
                    TargetPersonId = r.TargetPersonId,
                    TargetVehicleId = r.TargetVehicleId,
                    TargetPhoneId = r.TargetPhoneId,
                    TargetLocationId = r.TargetLocationId
                })
                .ToList()
        };

        return Ok(result);
    }

    [HttpGet("search")]
    public async Task<ActionResult<IReadOnlyList<CaseGridDto>>> SearchCases(
        [FromQuery] string keyword,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(keyword))
        {
            return BadRequest("Query parameter 'keyword' is required.");
        }

        var matchedCases = await _caseRepository.SearchCasesWithDetailsAsync(keyword, cancellationToken);

        var cases = matchedCases
            .OrderByDescending(c => c.OpenedOn)
            .Select(c => new CaseGridDto
            {
                CaseId = c.CaseId,
                CaseNumber = c.CaseNumber,
                Title = c.Title,
                Status = c.Status,
                OpenedOn = c.OpenedOn,
                ClosedOn = c.ClosedOn
            })
            .ToList();

        return Ok(cases);
    }

    [HttpGet("{id:int}/relationships")]
    public async Task<ActionResult<IReadOnlyList<CaseRelationshipDto>>> GetCaseRelationships(
        int id,
        CancellationToken cancellationToken)
    {
        var caseExists = await _caseRepository.CaseExistsAsync(id, cancellationToken);

        if (!caseExists)
        {
            return NotFound();
        }

        var relationships = await _caseRepository.GetCaseRelationshipsAsync(id, cancellationToken);

        var response = relationships
            .Select(r => new CaseRelationshipDto
            {
                RelationshipId = r.RelationshipId,
                RelationshipType = r.RelationshipType,
                ConfidenceScore = r.ConfidenceScore,
                Explanation = r.Description,
                DetectedOn = r.DetectedOn,
                SourcePersonId = r.SourcePersonId,
                SourceVehicleId = r.SourceVehicleId,
                SourcePhoneId = r.SourcePhoneId,
                SourceLocationId = r.SourceLocationId,
                TargetPersonId = r.TargetPersonId,
                TargetVehicleId = r.TargetVehicleId,
                TargetPhoneId = r.TargetPhoneId,
                TargetLocationId = r.TargetLocationId
            })
            .ToList();

        return Ok(response);
    }
}
