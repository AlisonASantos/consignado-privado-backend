using ConsignadoPrivado.Simulation.Domain.Entities;
using ConsignadoPrivado.Simulation.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ConsignadoPrivado.Simulation.ORM.Repositories;

public class SimulationRepository : ISimulationRepository
{
    private readonly SimulationContext _context;

    public SimulationRepository(SimulationContext context)
    {
        _context = context;
    }

    public async Task<CreditSimulation> CreateAsync(CreditSimulation simulation, CancellationToken cancellationToken = default)
    {
        await _context.Simulations.AddAsync(simulation, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return simulation;
    }

    public async Task<CreditSimulation?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Simulations.FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<CreditSimulation>> GetByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken = default)
    {
        return await _context.Simulations.Where(s => s.CustomerId == customerId).ToListAsync(cancellationToken);
    }

    public async Task<CreditSimulation> UpdateAsync(CreditSimulation simulation, CancellationToken cancellationToken = default)
    {
        _context.Simulations.Update(simulation);
        await _context.SaveChangesAsync(cancellationToken);
        return simulation;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var simulation = await GetByIdAsync(id, cancellationToken);
        if (simulation == null) return false;
        _context.Simulations.Remove(simulation);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}
