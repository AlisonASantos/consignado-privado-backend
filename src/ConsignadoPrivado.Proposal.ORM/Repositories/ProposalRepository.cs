using ConsignadoPrivado.Proposal.Domain.Entities;
using ConsignadoPrivado.Proposal.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ConsignadoPrivado.Proposal.ORM.Repositories;

public class ProposalRepository : IProposalRepository
{
    private readonly ProposalContext _context;

    public ProposalRepository(ProposalContext context)
    {
        _context = context;
    }

    public async Task<CreditProposal> CreateAsync(CreditProposal proposal, CancellationToken cancellationToken = default)
    {
        await _context.Proposals.AddAsync(proposal, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return proposal;
    }

    public async Task<CreditProposal?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Proposals.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<CreditProposal>> GetByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken = default)
    {
        return await _context.Proposals.Where(p => p.CustomerId == customerId).ToListAsync(cancellationToken);
    }

    public async Task<CreditProposal> UpdateAsync(CreditProposal proposal, CancellationToken cancellationToken = default)
    {
        _context.Proposals.Update(proposal);
        await _context.SaveChangesAsync(cancellationToken);
        return proposal;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var proposal = await GetByIdAsync(id, cancellationToken);
        if (proposal == null) return false;
        _context.Proposals.Remove(proposal);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}
