using ConsignadoPrivado.CreditEngine.Domain.Entities;

namespace ConsignadoPrivado.CreditEngine.Domain.Repositories;

public interface ICreditAnalysisRepository
{
    Task<CreditAnalysis> CreateAsync(CreditAnalysis analysis, CancellationToken cancellationToken = default);
    Task<CreditAnalysis?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<CreditAnalysis?> GetByProposalIdAsync(Guid proposalId, CancellationToken cancellationToken = default);
    Task<CreditAnalysis> UpdateAsync(CreditAnalysis analysis, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
