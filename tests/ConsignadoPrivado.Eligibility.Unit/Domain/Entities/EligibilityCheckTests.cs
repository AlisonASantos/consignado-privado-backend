using ConsignadoPrivado.Eligibility.Domain.Enums;
using ConsignadoPrivado.Eligibility.Unit.Domain.Entities.TestData;
using FluentAssertions;
using Xunit;

namespace ConsignadoPrivado.Eligibility.Unit.Domain.Entities;

public class EligibilityCheckTests
{
    [Fact(DisplayName = "Given eligible data When evaluating Then status is Eligible")]
    public void Evaluate_EligibleData_StatusEligible()
    {
        var check = EligibilityCheckTestData.GenerateEligible();

        check.Evaluate();

        check.Status.Should().Be(EligibilityStatus.Eligible);
        check.Reason.Should().Be(IneligibilityReason.None);
    }

    [Fact(DisplayName = "Given terminated employee When evaluating Then ineligible with NoActiveEmployment")]
    public void Evaluate_Terminated_Ineligible()
    {
        var check = EligibilityCheckTestData.GenerateTerminated();

        check.Evaluate();

        check.Status.Should().Be(EligibilityStatus.Ineligible);
        check.Reason.Should().Be(IneligibilityReason.NoActiveEmployment);
    }

    [Fact(DisplayName = "Given probation under 3 months When evaluating Then ineligible")]
    public void Evaluate_ProbationUnder3Months_Ineligible()
    {
        var check = EligibilityCheckTestData.GenerateProbation();

        check.Evaluate();

        check.Status.Should().Be(EligibilityStatus.Ineligible);
        check.Reason.Should().Be(IneligibilityReason.ProbationPeriod);
    }

    [Fact(DisplayName = "Given inactive agreement When evaluating Then ineligible")]
    public void Evaluate_InactiveAgreement_Ineligible()
    {
        var check = EligibilityCheckTestData.GenerateInactiveAgreement();

        check.Evaluate();

        check.Status.Should().Be(EligibilityStatus.Ineligible);
        check.Reason.Should().Be(IneligibilityReason.AgreementInactive);
    }

    [Fact(DisplayName = "Given amount below minimum When evaluating Then ineligible")]
    public void Evaluate_AmountBelowMinimum_Ineligible()
    {
        var check = EligibilityCheckTestData.GenerateAmountBelowMinimum();

        check.Evaluate();

        check.Status.Should().Be(EligibilityStatus.Ineligible);
        check.Reason.Should().Be(IneligibilityReason.AmountBelowMinimum);
    }

    [Fact(DisplayName = "Given amount above maximum When evaluating Then ineligible")]
    public void Evaluate_AmountAboveMaximum_Ineligible()
    {
        var check = EligibilityCheckTestData.GenerateAmountAboveMaximum();

        check.Evaluate();

        check.Status.Should().Be(EligibilityStatus.Ineligible);
        check.Reason.Should().Be(IneligibilityReason.AmountAboveMaximum);
    }

    [Fact(DisplayName = "Given installments out of range When evaluating Then ineligible")]
    public void Evaluate_InstallmentsOutOfRange_Ineligible()
    {
        var check = EligibilityCheckTestData.GenerateInstallmentsOutOfRange();

        check.Evaluate();

        check.Status.Should().Be(EligibilityStatus.Ineligible);
        check.Reason.Should().Be(IneligibilityReason.InstallmentsOutOfRange);
    }

    [Fact(DisplayName = "Given insufficient margin When evaluating Then ineligible")]
    public void Evaluate_InsufficientMargin_Ineligible()
    {
        var check = EligibilityCheckTestData.GenerateInsufficientMargin();

        check.Evaluate();

        check.Status.Should().Be(EligibilityStatus.Ineligible);
        check.Reason.Should().Be(IneligibilityReason.InsufficientMargin);
    }

    [Fact(DisplayName = "Given valid data When calculating max loan Then returns correct amount")]
    public void CalculateMaxLoan_ValidData_CorrectAmount()
    {
        var check = EligibilityCheckTestData.GenerateEligible();

        var maxLoan = check.CalculateMaxLoanAmount();

        var expected = check.GrossIncome * (check.MaxMarginPercentage / 100m) * check.AgreementMaxInstallments;
        maxLoan.Should().Be(expected);
    }

    [Fact(DisplayName = "Given expired check When checking IsExpired Then returns true")]
    public void IsExpired_ExpiredCheck_ReturnsTrue()
    {
        var check = EligibilityCheckTestData.GenerateEligible();
        check.ExpiresAt = DateTime.UtcNow.AddHours(-1);

        check.IsExpired().Should().BeTrue();
    }

    [Fact(DisplayName = "Given valid check When validating Then returns valid")]
    public void Validate_ValidCheck_ReturnsValid()
    {
        var check = EligibilityCheckTestData.GenerateEligible();

        var result = check.Validate();

        result.IsValid.Should().BeTrue();
    }
}
