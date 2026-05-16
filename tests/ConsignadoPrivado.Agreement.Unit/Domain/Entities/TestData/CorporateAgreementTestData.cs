using Bogus;
using ConsignadoPrivado.Agreement.Domain.Entities;
using ConsignadoPrivado.Agreement.Domain.Enums;

namespace ConsignadoPrivado.Agreement.Unit.Domain.Entities.TestData;

public static class CorporateAgreementTestData
{
    private static readonly Faker<CorporateAgreement> AgreementFaker = new Faker<CorporateAgreement>()
        .RuleFor(a => a.Id, f => Guid.NewGuid())
        .RuleFor(a => a.CompanyName, f => f.Company.CompanyName())
        .RuleFor(a => a.CNPJ, f => f.Random.ReplaceNumbers("##############"))
        .RuleFor(a => a.ContactEmail, f => f.Internet.Email())
        .RuleFor(a => a.ContactPhone, f => "+55" + f.Random.ReplaceNumbers("##########"))
        .RuleFor(a => a.MaxLoanAmount, f => f.Finance.Amount(50000, 500000))
        .RuleFor(a => a.MinLoanAmount, f => f.Finance.Amount(1000, 10000))
        .RuleFor(a => a.InterestRate, f => f.Random.Decimal(0.5m, 2.5m))
        .RuleFor(a => a.MaxInstallments, 84)
        .RuleFor(a => a.MinInstallments, 6)
        .RuleFor(a => a.MaxMarginPercentage, f => f.Random.Decimal(30, 40))
        .RuleFor(a => a.Status, AgreementStatus.Active)
        .RuleFor(a => a.StartDate, f => f.Date.Past(1))
        .RuleFor(a => a.EndDate, f => f.Date.Future(2));

    public static CorporateAgreement GenerateValid() => AgreementFaker.Generate();

    public static CorporateAgreement GenerateExpired()
    {
        var agreement = AgreementFaker.Generate();
        agreement.EndDate = DateTime.UtcNow.AddDays(-1);
        return agreement;
    }
}
