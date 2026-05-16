using ConsignadoPrivado.Agreement.Domain.Enums;
using ConsignadoPrivado.Agreement.Unit.Domain.Entities.TestData;
using FluentAssertions;
using Xunit;

namespace ConsignadoPrivado.Agreement.Unit.Domain.Entities;

public class CorporateAgreementTests
{
    [Fact(DisplayName = "Given valid data When creating agreement Then status is Active")]
    public void CreateAgreement_ValidData_StatusActive()
    {
        var agreement = CorporateAgreementTestData.GenerateValid();

        agreement.Status.Should().Be(AgreementStatus.Active);
    }

    [Fact(DisplayName = "Given active agreement When deactivating Then status is Inactive")]
    public void Deactivate_ActiveAgreement_StatusInactive()
    {
        var agreement = CorporateAgreementTestData.GenerateValid();

        agreement.Deactivate();

        agreement.Status.Should().Be(AgreementStatus.Inactive);
    }

    [Fact(DisplayName = "Given agreement When suspending Then status is Suspended")]
    public void Suspend_Agreement_StatusSuspended()
    {
        var agreement = CorporateAgreementTestData.GenerateValid();

        agreement.Suspend();

        agreement.Status.Should().Be(AgreementStatus.Suspended);
    }

    [Fact(DisplayName = "Given expired agreement When activating Then throws exception")]
    public void Activate_ExpiredAgreement_ThrowsException()
    {
        var agreement = CorporateAgreementTestData.GenerateExpired();
        agreement.Deactivate();

        var act = () => agreement.Activate();

        act.Should().Throw<InvalidOperationException>();
    }

    [Fact(DisplayName = "Given valid loan parameters When checking IsValidForLoan Then returns true")]
    public void IsValidForLoan_ValidParams_ReturnsTrue()
    {
        var agreement = CorporateAgreementTestData.GenerateValid();

        var result = agreement.IsValidForLoan(agreement.MinLoanAmount + 100, agreement.MinInstallments + 1);

        result.Should().BeTrue();
    }

    [Fact(DisplayName = "Given amount exceeding max When checking IsValidForLoan Then returns false")]
    public void IsValidForLoan_AmountExceedsMax_ReturnsFalse()
    {
        var agreement = CorporateAgreementTestData.GenerateValid();

        var result = agreement.IsValidForLoan(agreement.MaxLoanAmount + 1, agreement.MinInstallments);

        result.Should().BeFalse();
    }

    [Fact(DisplayName = "Given valid agreement When validating Then returns valid")]
    public void Validate_ValidAgreement_ReturnsValid()
    {
        var agreement = CorporateAgreementTestData.GenerateValid();

        var result = agreement.Validate();

        result.IsValid.Should().BeTrue();
    }
}
