using ConsignadoPrivado.Agreement.Domain.Entities;

namespace ConsignadoPrivado.Agreement.Domain.Repositories;

public interface IAgreementRepository
{
    Task<CorporateAgreement> CreateAsync(CorporateAgreement agreement, CancellationToken cancellationToken = default);
    Task<CorporateAgreement?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<CorporateAgreement?> GetByCNPJAsync(string cnpj, CancellationToken cancellationToken = default);
    Task<IEnumerable<CorporateAgreement>> GetActiveAsync(CancellationToken cancellationToken = default);
    Task<CorporateAgreement> UpdateAsync(CorporateAgreement agreement, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
