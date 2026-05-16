using ConsignadoPrivado.Eligibility.Domain.Entities;
using ConsignadoPrivado.Eligibility.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ConsignadoPrivado.Eligibility.ORM.Repositories;

public class EligibilityRepository : IEligibilityRepository
{
    private readonly EligibilityContext _context;

    public EligibilityRepository(EligibilityContext context)
    {
        _context = context;
    }

    public async Task<EligibilityCheck> CreateAsync(EligibilityCheck check, CancellationToken cancellationToken = default)
    {
        await _context.EligibilityChecks.AddAsync(check, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return check;
    }

    public async Task<EligibilityCheck?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.EligibilityChecks.FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<EligibilityCheck>> GetByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken = default)
    {
        return await _context.EligibilityChecks
            .Where(e => e.CustomerId == customerId)
            .OrderByDescending(e => e.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<EligibilityCheck> UpdateAsync(EligibilityCheck check, CancellationToken cancellationToken = default)
    {
        _context.EligibilityChecks.Update(check);
        await _context.SaveChangesAsync(cancellationToken);
        return check;
    }
}
