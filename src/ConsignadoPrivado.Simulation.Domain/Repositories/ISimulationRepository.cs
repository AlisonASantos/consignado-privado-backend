using ConsignadoPrivado.Simulation.Domain.Entities;

namespace ConsignadoPrivado.Simulation.Domain.Repositories;

public interface ISimulationRepository
{
    Task<CreditSimulation> CreateAsync(CreditSimulation simulation, CancellationToken cancellationToken = default);
    Task<CreditSimulation?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<CreditSimulation>> GetByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken = default);
    Task<CreditSimulation> UpdateAsync(CreditSimulation simulation, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
