using ConsignadoPrivado.Simulation.Domain.Enums;

namespace ConsignadoPrivado.Simulation.WebApi.Features.Simulations.CreateSimulation;

public class CreateSimulationRequest
{
    public Guid CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public decimal RequestedAmount { get; set; }
    public int NumberOfInstallments { get; set; }
    public decimal InterestRate { get; set; }
    public CalculationMethod Method { get; set; }
}
