using Bogus;
using ConsignadoPrivado.Eligibility.Domain.Entities;
using ConsignadoPrivado.Eligibility.Domain.Enums;

namespace ConsignadoPrivado.Eligibility.Unit.Domain.Entities.TestData;

public static class EligibilityCheckTestData
{
    private static readonly Faker<EligibilityCheck> EligibleFaker = new Faker<EligibilityCheck>()
        .RuleFor(e => e.Id, f => Guid.NewGuid())
        .RuleFor(e => e.CPF, f => f.Random.String2(11, "0123456789"))
        .RuleFor(e => e.CustomerId, f => Guid.NewGuid())
        .RuleFor(e => e.AgreementId, f => Guid.NewGuid())
        .RuleFor(e => e.RequestedAmount, f => 10000m)
        .RuleFor(e => e.RequestedInstallments, f => 24)
        .RuleFor(e => e.GrossIncome, f => 8000m)
        .RuleFor(e => e.AvailableMargin, f => 2400m)
        .RuleFor(e => e.MaxMarginPercentage, f => 35m)
        .RuleFor(e => e.EmploymentStatus, f => EmploymentStatus.Active)
        .RuleFor(e => e.EmploymentStartDate, f => DateTime.UtcNow.AddYears(-2))
        .RuleFor(e => e.AgreementMinAmount, f => 1000m)
        .RuleFor(e => e.AgreementMaxAmount, f => 100000m)
        .RuleFor(e => e.AgreementMinInstallments, f => 6)
        .RuleFor(e => e.AgreementMaxInstallments, f => 96)
        .RuleFor(e => e.IsAgreementActive, f => true)
        .RuleFor(e => e.CreatedAt, f => DateTime.UtcNow);

    public static EligibilityCheck GenerateEligible() => EligibleFaker.Generate();

    public static EligibilityCheck GenerateTerminated()
    {
        var check = EligibleFaker.Generate();
        check.EmploymentStatus = EmploymentStatus.Terminated;
        return check;
    }

    public static EligibilityCheck GenerateInsufficientMargin()
    {
        var check = EligibleFaker.Generate();
        check.AvailableMargin = 100m;
        check.RequestedAmount = 50000m;
        check.RequestedInstallments = 12;
        return check;
    }

    public static EligibilityCheck GenerateInactiveAgreement()
    {
        var check = EligibleFaker.Generate();
        check.IsAgreementActive = false;
        return check;
    }

    public static EligibilityCheck GenerateProbation()
    {
        var check = EligibleFaker.Generate();
        check.EmploymentStatus = EmploymentStatus.Probation;
        check.EmploymentStartDate = DateTime.UtcNow.AddMonths(-1);
        return check;
    }

    public static EligibilityCheck GenerateAmountBelowMinimum()
    {
        var check = EligibleFaker.Generate();
        check.RequestedAmount = 500m;
        check.AgreementMinAmount = 1000m;
        return check;
    }

    public static EligibilityCheck GenerateAmountAboveMaximum()
    {
        var check = EligibleFaker.Generate();
        check.RequestedAmount = 200000m;
        check.AgreementMaxAmount = 100000m;
        return check;
    }

    public static EligibilityCheck GenerateInstallmentsOutOfRange()
    {
        var check = EligibleFaker.Generate();
        check.RequestedInstallments = 120;
        check.AgreementMaxInstallments = 96;
        return check;
    }
}
