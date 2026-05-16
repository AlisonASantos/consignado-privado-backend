using ConsignadoPrivado.CreditEngine.Domain.Entities;
using ConsignadoPrivado.CreditEngine.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ConsignadoPrivado.CreditEngine.ORM.Repositories;

public class CreditAnalysisRepository : ICreditAnalysisRepository
{
    private readonly CreditEngineContext _context;

    public CreditAnalysisRepository(CreditEngineContext context)
    {
        _context = context;
    }

    public async Task<CreditAnalysis> CreateAsync(CreditAnalysis analysis, CancellationToken cancellationToken = default)
    {
        await _context.CreditAnalyses.AddAsync(analysis, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return analysis;
    }

    public async Task<CreditAnalysis?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.CreditAnalyses.FirstOrDefaultAsync(a => a.Id == id, cancellationToken);
    }

    public async Task<CreditAnalysis?> GetByProposalIdAsync(Guid proposalId, CancellationToken cancellationToken = default)
    {
        return await _context.CreditAnalyses.FirstOrDefaultAsync(a => a.ProposalId == proposalId, cancellationToken);
    }

    public async Task<CreditAnalysis> UpdateAsync(CreditAnalysis analysis, CancellationToken cancellationToken = default)
    {
        _context.CreditAnalyses.Update(analysis);
        await _context.SaveChangesAsync(cancellationToken);
        return analysis;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var analysis = await GetByIdAsync(id, cancellationToken);
        if (analysis == null) return false;
        _context.CreditAnalyses.Remove(analysis);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}
