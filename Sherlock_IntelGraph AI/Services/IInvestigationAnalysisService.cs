using EvidenceRelationship.API.DTOs;

namespace EvidenceRelationship.API.Services;

public interface IInvestigationAnalysisService
{
    Task<InvestigationAnalysisResponse> AnalyzeAsync(
        InvestigationAnalysisRequest request,
        CancellationToken cancellationToken);
}
