using ConsignadoPrivado.Common;
using ConsignadoPrivado.Common.Validation;
using ConsignadoPrivado.Eligibility.Domain.Enums;
using ConsignadoPrivado.Eligibility.Domain.Validation;

namespace ConsignadoPrivado.Eligibility.Domain.Entities;

public class EligibilityCheck : BaseEntity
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
    public EligibilityStatus Status { get; set; }
    public IneligibilityReason Reason { get; set; }
    public decimal CalculatedMaxLoanAmount { get; set; }
    public DateTime ExpiresAt { get; set; }

    public EligibilityCheck()
    {
        Status = EligibilityStatus.PendingVerification;
        Reason = IneligibilityReason.None;
        ExpiresAt = DateTime.UtcNow.AddHours(24);
    }

    public void Evaluate()
    {
        if (EmploymentStatus == EmploymentStatus.Terminated)
        {
            SetIneligible(IneligibilityReason.NoActiveEmployment);
            return;
        }

        if (EmploymentStatus == EmploymentStatus.Probation)
        {
            var monthsEmployed = (DateTime.UtcNow - EmploymentStartDate).Days / 30;
            if (monthsEmployed < 3)
            {
                SetIneligible(IneligibilityReason.ProbationPeriod);
                return;
            }
        }

        if (!IsAgreementActive)
        {
            SetIneligible(IneligibilityReason.AgreementInactive);
            return;
        }

        if (RequestedAmount < AgreementMinAmount)
        {
            SetIneligible(IneligibilityReason.AmountBelowMinimum);
            return;
        }

        if (RequestedAmount > AgreementMaxAmount)
        {
            SetIneligible(IneligibilityReason.AmountAboveMaximum);
            return;
        }

        if (RequestedInstallments < AgreementMinInstallments || RequestedInstallments > AgreementMaxInstallments)
        {
            SetIneligible(IneligibilityReason.InstallmentsOutOfRange);
            return;
        }

        CalculatedMaxLoanAmount = CalculateMaxLoanAmount();

        if (AvailableMargin <= 0)
        {
            SetIneligible(IneligibilityReason.InsufficientMargin);
            return;
        }

        var estimatedInstallment = RequestedAmount / RequestedInstallments;
        if (estimatedInstallment > AvailableMargin)
        {
            SetIneligible(IneligibilityReason.InsufficientMargin);
            return;
        }

        Status = EligibilityStatus.Eligible;
        Reason = IneligibilityReason.None;
        UpdatedAt = DateTime.UtcNow;
    }

    public decimal CalculateMaxLoanAmount()
    {
        var maxInstallmentValue = GrossIncome * (MaxMarginPercentage / 100m);
        return maxInstallmentValue * AgreementMaxInstallments;
    }

    public bool IsExpired() => DateTime.UtcNow > ExpiresAt;

    public bool IsEligible() => Status == EligibilityStatus.Eligible && !IsExpired();

    private void SetIneligible(IneligibilityReason reason)
    {
        Status = EligibilityStatus.Ineligible;
        Reason = reason;
        UpdatedAt = DateTime.UtcNow;
    }

    public ValidationResultDetail Validate()
    {
        var validator = new EligibilityCheckValidator();
        var result = validator.Validate(this);
        return new ValidationResultDetail
        {
            IsValid = result.IsValid,
            Errors = result.Errors.Select(o => (ValidationErrorDetail)o)
        };
    }
}
