using ConsignadoPrivado.Simulation.Domain.Enums;

namespace ConsignadoPrivado.Simulation.Application.CreateSimulation;

public class CreateSimulationResult
{
    public Guid Id { get; set; }
    public decimal RequestedAmount { get; set; }
    public int NumberOfInstallments { get; set; }
    public decimal InterestRate { get; set; }
    public decimal MonthlyPayment { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal CET { get; set; }
    public decimal IOF { get; set; }
    public CalculationMethod Method { get; set; }
    public SimulationStatus Status { get; set; }
}
