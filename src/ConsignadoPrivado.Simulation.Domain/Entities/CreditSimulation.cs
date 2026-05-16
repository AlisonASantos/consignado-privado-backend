using ConsignadoPrivado.Common;
using ConsignadoPrivado.Common.Validation;
using ConsignadoPrivado.Simulation.Domain.Enums;
using ConsignadoPrivado.Simulation.Domain.Validation;

namespace ConsignadoPrivado.Simulation.Domain.Entities;

public class CreditSimulation : BaseEntity
{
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

    public CreditSimulation()
    {
        Status = SimulationStatus.Created;
    }

    public void CalculatePrice()
    {
        var monthlyRate = InterestRate / 100m;
        var n = NumberOfInstallments;

        if (monthlyRate > 0)
        {
            var factor = (decimal)Math.Pow((double)(1 + monthlyRate), n);
            MonthlyPayment = Math.Round(RequestedAmount * (monthlyRate * factor) / (factor - 1), 2);
        }
        else
        {
            MonthlyPayment = Math.Round(RequestedAmount / n, 2);
        }

        TotalAmount = Math.Round(MonthlyPayment * n, 2);
        IOF = Math.Round(RequestedAmount * 0.0038m + (RequestedAmount * 0.000082m * n), 2);
        CET = Math.Round((TotalAmount - RequestedAmount + IOF) / RequestedAmount * 100m / (n / 12m), 2);
        Method = CalculationMethod.PRICE;
    }

    public void CalculateSAC()
    {
        var monthlyRate = InterestRate / 100m;
        var n = NumberOfInstallments;
        var amortization = Math.Round(RequestedAmount / n, 2);
        var firstPayment = amortization + (RequestedAmount * monthlyRate);

        MonthlyPayment = Math.Round(firstPayment, 2);
        TotalAmount = 0;
        for (int i = 0; i < n; i++)
        {
            var balance = RequestedAmount - (amortization * i);
            TotalAmount += amortization + (balance * monthlyRate);
        }
        TotalAmount = Math.Round(TotalAmount, 2);
        IOF = Math.Round(RequestedAmount * 0.0038m + (RequestedAmount * 0.000082m * n), 2);
        CET = Math.Round((TotalAmount - RequestedAmount + IOF) / RequestedAmount * 100m / (n / 12m), 2);
        Method = CalculationMethod.SAC;
    }

    public void MarkAsProposalGenerated()
    {
        Status = SimulationStatus.ProposalGenerated;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Expire()
    {
        Status = SimulationStatus.Expired;
        UpdatedAt = DateTime.UtcNow;
    }

    public ValidationResultDetail Validate()
    {
        var validator = new CreditSimulationValidator();
        var result = validator.Validate(this);
        return new ValidationResultDetail
        {
            IsValid = result.IsValid,
            Errors = result.Errors.Select(o => (ValidationErrorDetail)o)
        };
    }
}
