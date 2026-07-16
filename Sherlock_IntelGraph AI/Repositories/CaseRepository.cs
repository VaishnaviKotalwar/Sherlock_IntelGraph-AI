using EvidenceRelationship.API.Data;
using EvidenceRelationship.API.Models;
using Microsoft.EntityFrameworkCore;

namespace EvidenceRelationship.API.Repositories;

public sealed class CaseRepository : ICaseRepository
{
    private readonly EvidenceDbContext _dbContext;

    public CaseRepository(EvidenceDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Case?> GetGraphDataAsync(int caseId, CancellationToken cancellationToken)
    {
        return await _dbContext.Cases
            .AsNoTracking()
            .Include(c => c.CasePersons)
                .ThenInclude(cp => cp.Person)
            .Include(c => c.CaseVehicles)
                .ThenInclude(cv => cv.Vehicle)
            .Include(c => c.CasePhones)
                .ThenInclude(cp => cp.Phone)
            .Include(c => c.CaseLocations)
                .ThenInclude(cl => cl.Location)
            .Include(c => c.Relationships
                .Where(r => !EF.Functions.Like(r.RelationshipType, "%Different MO%")))
                
            .AsSplitQuery()
            .SingleOrDefaultAsync(c => c.CaseId == caseId, cancellationToken);
    }

    public async Task<Case?> GetCaseWithRelatedDataAsync(int caseId, CancellationToken cancellationToken)
    {
        return await GetGraphDataAsync(caseId, cancellationToken);
    }

    public async Task<IReadOnlyList<Case>> GetAllCasesWithRelatedDataAsync(CancellationToken cancellationToken)
    {
        return await _dbContext.Cases
            .AsNoTracking()
            .Include(c => c.CasePersons)
                .ThenInclude(cp => cp.Person)
            .Include(c => c.CaseVehicles)
                .ThenInclude(cv => cv.Vehicle)
            .Include(c => c.CasePhones)
                .ThenInclude(cp => cp.Phone)
            .Include(c => c.CaseLocations)
                .ThenInclude(cl => cl.Location)
            .Include(c => c.Relationships)
            .AsSplitQuery()
            .ToListAsync(cancellationToken);
    }

    public async Task SaveRelationshipsAsync(
        int sourceCaseId,
        IReadOnlyList<Relationship> relationships,
        CancellationToken cancellationToken)
    {
        var existingGenerated = await _dbContext.Relationships
            .Where(r => r.CaseId == sourceCaseId && r.Description != null && r.Description.StartsWith("[Analysis]"))
            .ToListAsync(cancellationToken);

        if (existingGenerated.Count > 0)
        {
            _dbContext.Relationships.RemoveRange(existingGenerated);
        }

        if (relationships.Count > 0)
        {
            await _dbContext.Relationships.AddRangeAsync(relationships, cancellationToken);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<Case?> GetCaseWithDetailsAsync(int caseId, CancellationToken cancellationToken)
    {
        return await GetCaseWithRelatedDataAsync(caseId, cancellationToken);
    }

    public async Task<IReadOnlyList<Case>> SearchCasesWithDetailsAsync(string keyword, CancellationToken cancellationToken)
    {
        var term = $"%{keyword.Trim()}%";

        return await _dbContext.Cases
            .AsNoTracking()
            .Include(c => c.CasePersons)
                .ThenInclude(cp => cp.Person)
            .Include(c => c.CaseVehicles)
                .ThenInclude(cv => cv.Vehicle)
            .Include(c => c.CasePhones)
                .ThenInclude(cp => cp.Phone)
            .Include(c => c.CaseLocations)
                .ThenInclude(cl => cl.Location)
            .Where(c =>
                EF.Functions.Like(c.CaseNumber, term) ||
                c.CasePersons.Any(cp =>
                    EF.Functions.Like(cp.Person.FirstName, term) ||
                    EF.Functions.Like(cp.Person.LastName, term) ||
                    (cp.Person.Alias != null && EF.Functions.Like(cp.Person.Alias, term))) ||
                c.CaseVehicles.Any(cv => EF.Functions.Like(cv.Vehicle.PlateNumber, term)) ||
                c.CasePhones.Any(cph => EF.Functions.Like(cph.Phone.PhoneNumber, term)))
            .OrderByDescending(c => c.OpenedOn)
            .AsSplitQuery()
            .ToListAsync(cancellationToken);
    }

    public Task<bool> CaseExistsAsync(int caseId, CancellationToken cancellationToken)
    {
        return _dbContext.Cases
            .AsNoTracking()
            .AnyAsync(c => c.CaseId == caseId, cancellationToken);
    }

    public async Task<IReadOnlyList<Relationship>> GetCaseRelationshipsAsync(int caseId, CancellationToken cancellationToken)
    {
        return await _dbContext.Relationships
            .AsNoTracking()
            .Where(r => r.CaseId == caseId)
            .OrderByDescending(r => r.DetectedOn)
            .ToListAsync(cancellationToken);
    }
}
