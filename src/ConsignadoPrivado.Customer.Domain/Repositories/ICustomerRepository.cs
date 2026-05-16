using ConsignadoPrivado.Customer.Domain.Entities;

namespace ConsignadoPrivado.Customer.Domain.Repositories;

public interface ICustomerRepository
{
    Task<CustomerProfile> CreateAsync(CustomerProfile customer, CancellationToken cancellationToken = default);
    Task<CustomerProfile?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<CustomerProfile?> GetByCPFAsync(string cpf, CancellationToken cancellationToken = default);
    Task<CustomerProfile> UpdateAsync(CustomerProfile customer, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
