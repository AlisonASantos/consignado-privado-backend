using ConsignadoPrivado.Simulation.Domain.Enums;

namespace ConsignadoPrivado.Simulation.WebApi.Features.Simulations.GetSimulation;

public class GetSimulationResponse
{
    public Guid Id { get; set; }
    public Guid CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public decimal RequestedAmount { get; set; }
    public int NumberOfInstallments { get; set; }
    public decimal InterestRate { get; set; }
    public decimal MonthlyPayment { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal CET { get; set; }
    public decimal IOF { get; set; }
    public CalculationMethod Method { get; set; }
    public SimulationStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
}
