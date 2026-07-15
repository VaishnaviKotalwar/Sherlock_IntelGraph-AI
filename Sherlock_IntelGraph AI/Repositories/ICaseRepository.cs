using EvidenceRelationship.API.Models;

namespace EvidenceRelationship.API.Repositories;

public interface ICaseRepository
{
    Task<Case?> GetGraphDataAsync(int caseId, CancellationToken cancellationToken);

    Task<Case?> GetCaseWithRelatedDataAsync(int caseId, CancellationToken cancellationToken);
    Task<IReadOnlyList<Case>> GetAllCasesWithRelatedDataAsync(CancellationToken cancellationToken);
    Task SaveRelationshipsAsync(int sourceCaseId, IReadOnlyList<Relationship> relationships, CancellationToken cancellationToken);

    Task<Case?> GetCaseWithDetailsAsync(int caseId, CancellationToken cancellationToken);
    Task<IReadOnlyList<Case>> SearchCasesWithDetailsAsync(string keyword, CancellationToken cancellationToken);
    Task<bool> CaseExistsAsync(int caseId, CancellationToken cancellationToken);
    Task<IReadOnlyList<Relationship>> GetCaseRelationshipsAsync(int caseId, CancellationToken cancellationToken);
}
