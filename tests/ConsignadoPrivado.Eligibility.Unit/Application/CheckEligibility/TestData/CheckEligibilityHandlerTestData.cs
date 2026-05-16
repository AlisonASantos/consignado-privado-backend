using Bogus;
using ConsignadoPrivado.Eligibility.Application.CheckEligibility;
using ConsignadoPrivado.Eligibility.Domain.Enums;

namespace ConsignadoPrivado.Eligibility.Unit.Application.CheckEligibility.TestData;

public static class CheckEligibilityHandlerTestData
{
    private static readonly Faker<CheckEligibilityCommand> CommandFaker = new Faker<CheckEligibilityCommand>()
        .RuleFor(c => c.CPF, f => f.Random.String2(11, "0123456789"))
        .RuleFor(c => c.CustomerId, f => Guid.NewGuid())
        .RuleFor(c => c.AgreementId, f => Guid.NewGuid())
        .RuleFor(c => c.RequestedAmount, f => 10000m)
        .RuleFor(c => c.RequestedInstallments, f => 24)
        .RuleFor(c => c.GrossIncome, f => 8000m)
        .RuleFor(c => c.AvailableMargin, f => 2400m)
        .RuleFor(c => c.MaxMarginPercentage, f => 35m)
        .RuleFor(c => c.EmploymentStatus, f => EmploymentStatus.Active)
        .RuleFor(c => c.EmploymentStartDate, f => DateTime.UtcNow.AddYears(-2))
        .RuleFor(c => c.AgreementMinAmount, f => 1000m)
        .RuleFor(c => c.AgreementMaxAmount, f => 100000m)
        .RuleFor(c => c.AgreementMinInstallments, f => 6)
        .RuleFor(c => c.AgreementMaxInstallments, f => 96)
        .RuleFor(c => c.IsAgreementActive, f => true);

    public static CheckEligibilityCommand GenerateValidCommand() => CommandFaker.Generate();

    public static CheckEligibilityCommand GenerateInvalidCommand()
    {
        return new CheckEligibilityCommand
        {
            CPF = "123",
            CustomerId = Guid.Empty,
            AgreementId = Guid.Empty,
            RequestedAmount = -1,
            RequestedInstallments = 0,
            GrossIncome = 0,
            AvailableMargin = -1,
            MaxMarginPercentage = 0
        };
    }
}
