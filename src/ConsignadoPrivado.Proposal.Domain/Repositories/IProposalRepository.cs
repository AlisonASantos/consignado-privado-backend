using ConsignadoPrivado.Proposal.Domain.Entities;

namespace ConsignadoPrivado.Proposal.Domain.Repositories;

public interface IProposalRepository
{
    Task<CreditProposal> CreateAsync(CreditProposal proposal, CancellationToken cancellationToken = default);
    Task<CreditProposal?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<CreditProposal>> GetByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken = default);
    Task<CreditProposal> UpdateAsync(CreditProposal proposal, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
