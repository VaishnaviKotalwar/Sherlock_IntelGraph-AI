using EvidenceRelationship.API.Data;
using EvidenceRelationship.API.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EvidenceRelationship.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CasesController : ControllerBase
{
    private readonly EvidenceDbContext _dbContext;

    public CasesController(EvidenceDbContext dbContext)
    {
        _dbContext = dbContext;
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
        var caseDetails = await _dbContext.Cases
            .AsNoTracking()
            .Include(c => c.Persons)
            .Include(c => c.Vehicles)
            .Include(c => c.Phones)
            .Include(c => c.Locations)
            .Include(c => c.Relationships)
            .SingleOrDefaultAsync(c => c.CaseId == id, cancellationToken);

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
            Suspects = caseDetails.Persons
                .OrderBy(p => p.LastName)
                .ThenBy(p => p.FirstName)
                .Select(p => new SuspectDto
                {
                    PersonId = p.PersonId,
                    FirstName = p.FirstName,
                    LastName = p.LastName,
                    Alias = p.Alias,
                    DateOfBirth = p.DateOfBirth,
                    GovernmentId = p.GovernmentId,
                    IsPersonOfInterest = p.IsPersonOfInterest
                })
                .ToList(),
            Vehicles = caseDetails.Vehicles
                .OrderBy(v => v.PlateNumber)
                .Select(v => new VehicleDto
                {
                    VehicleId = v.VehicleId,
                    PlateNumber = v.PlateNumber,
                    Vin = v.Vin,
                    Make = v.Make,
                    Model = v.Model,
                    Color = v.Color,
                    Year = v.Year,
                    IsStolen = v.IsStolen
                })
                .ToList(),
            Phones = caseDetails.Phones
                .OrderBy(p => p.PhoneNumber)
                .Select(p => new PhoneDto
                {
                    PhoneId = p.PhoneId,
                    PhoneNumber = p.PhoneNumber,
                    Imei = p.Imei,
                    Imsi = p.Imsi,
                    Carrier = p.Carrier,
                    IsBurner = p.IsBurner
                })
                .ToList(),
            Locations = caseDetails.Locations
                .OrderBy(l => l.ObservedAt)
                .Select(l => new LocationDto
                {
                    LocationId = l.LocationId,
                    Name = l.Name,
                    Address = l.Address,
                    Latitude = l.Latitude,
                    Longitude = l.Longitude,
                    ObservedAt = l.ObservedAt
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

        var term = $"%{keyword.Trim()}%";

        var cases = await _dbContext.Cases
            .AsNoTracking()
            .Where(c =>
                EF.Functions.Like(c.CaseNumber, term) ||
                c.Persons.Any(p =>
                    EF.Functions.Like(p.FirstName, term) ||
                    EF.Functions.Like(p.LastName, term) ||
                    (p.Alias != null && EF.Functions.Like(p.Alias, term))) ||
                c.Vehicles.Any(v => EF.Functions.Like(v.PlateNumber, term)) ||
                c.Phones.Any(p => EF.Functions.Like(p.PhoneNumber, term)))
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

    [HttpGet("{id:int}/relationships")]
    public async Task<ActionResult<IReadOnlyList<CaseRelationshipDto>>> GetCaseRelationships(
        int id,
        CancellationToken cancellationToken)
    {
        var caseExists = await _dbContext.Cases
            .AsNoTracking()
            .AnyAsync(c => c.CaseId == id, cancellationToken);

        if (!caseExists)
        {
            return NotFound();
        }

        var relationships = await _dbContext.Relationships
            .AsNoTracking()
            .Where(r => r.CaseId == id)
            .OrderByDescending(r => r.DetectedOn)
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
            .ToListAsync(cancellationToken);

        return Ok(relationships);
    }
}
