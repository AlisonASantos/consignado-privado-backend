using ConsignadoPrivado.Simulation.Domain.Entities;

namespace ConsignadoPrivado.Simulation.Domain.Events;

public class SimulationCreatedEvent
{
    public CreditSimulation Simulation { get; }
    public DateTime OccurredAt { get; }

    public SimulationCreatedEvent(CreditSimulation simulation)
    {
        Simulation = simulation;
        OccurredAt = DateTime.UtcNow;
    }
}
