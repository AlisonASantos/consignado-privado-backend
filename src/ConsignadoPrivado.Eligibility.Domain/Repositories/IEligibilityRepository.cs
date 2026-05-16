using ConsignadoPrivado.Eligibility.Domain.Entities;

namespace ConsignadoPrivado.Eligibility.Domain.Repositories;

public interface IEligibilityRepository
{
    Task<EligibilityCheck> CreateAsync(EligibilityCheck check, CancellationToken cancellationToken = default);
    Task<EligibilityCheck?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<EligibilityCheck>> GetByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken = default);
    Task<EligibilityCheck> UpdateAsync(EligibilityCheck check, CancellationToken cancellationToken = default);
}
