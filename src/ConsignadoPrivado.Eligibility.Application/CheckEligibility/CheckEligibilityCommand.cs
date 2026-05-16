using ConsignadoPrivado.Eligibility.Domain.Enums;
using MediatR;

namespace ConsignadoPrivado.Eligibility.Application.CheckEligibility;

public class CheckEligibilityCommand : IRequest<CheckEligibilityResult>
{
    public string CPF { get; set; } = string.Empty;
    public Guid CustomerId { get; set; }
    public Guid AgreementId { get; set; }
    public decimal RequestedAmount { get; set; }
    public int RequestedInstallments { get; set; }
    public decimal GrossIncome { get; set; }
    public decimal AvailableMargin { get; set; }
    public decimal MaxMarginPercentage { get; set; }
    public EmploymentStatus EmploymentStatus { get; set; }
    public DateTime EmploymentStartDate { get; set; }
    public decimal AgreementMinAmount { get; set; }
    public decimal AgreementMaxAmount { get; set; }
    public int AgreementMinInstallments { get; set; }
    public int AgreementMaxInstallments { get; set; }
    public bool IsAgreementActive { get; set; }
}
