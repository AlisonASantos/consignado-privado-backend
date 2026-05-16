using ConsignadoPrivado.Agreement.Domain.Entities;
using ConsignadoPrivado.Agreement.Domain.Enums;
using ConsignadoPrivado.Agreement.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ConsignadoPrivado.Agreement.ORM.Repositories;

public class AgreementRepository : IAgreementRepository
{
    private readonly AgreementContext _context;

    public AgreementRepository(AgreementContext context)
    {
        _context = context;
    }

    public async Task<CorporateAgreement> CreateAsync(CorporateAgreement agreement, CancellationToken cancellationToken = default)
    {
        await _context.Agreements.AddAsync(agreement, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return agreement;
    }

    public async Task<CorporateAgreement?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Agreements.FirstOrDefaultAsync(a => a.Id == id, cancellationToken);
    }

    public async Task<CorporateAgreement?> GetByCNPJAsync(string cnpj, CancellationToken cancellationToken = default)
    {
        return await _context.Agreements.FirstOrDefaultAsync(a => a.CNPJ == cnpj, cancellationToken);
    }

    public async Task<IEnumerable<CorporateAgreement>> GetActiveAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Agreements.Where(a => a.Status == AgreementStatus.Active).ToListAsync(cancellationToken);
    }

    public async Task<CorporateAgreement> UpdateAsync(CorporateAgreement agreement, CancellationToken cancellationToken = default)
    {
        _context.Agreements.Update(agreement);
        await _context.SaveChangesAsync(cancellationToken);
        return agreement;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var agreement = await GetByIdAsync(id, cancellationToken);
        if (agreement == null) return false;
        _context.Agreements.Remove(agreement);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}
