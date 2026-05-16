using MediatR;

namespace ConsignadoPrivado.Simulation.Application.GetSimulation;

public class GetSimulationCommand : IRequest<GetSimulationResult>
{
    public Guid Id { get; set; }
}
