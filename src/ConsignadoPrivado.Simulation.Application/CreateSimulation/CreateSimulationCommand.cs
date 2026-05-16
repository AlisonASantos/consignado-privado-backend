using ConsignadoPrivado.Simulation.Domain.Enums;
using MediatR;

namespace ConsignadoPrivado.Simulation.Application.CreateSimulation;

public class CreateSimulationCommand : IRequest<CreateSimulationResult>
{
    public Guid CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public decimal RequestedAmount { get; set; }
    public int NumberOfInstallments { get; set; }
    public decimal InterestRate { get; set; }
    public CalculationMethod Method { get; set; }
}
