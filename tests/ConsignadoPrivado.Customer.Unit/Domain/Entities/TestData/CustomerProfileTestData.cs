using Bogus;
using ConsignadoPrivado.Customer.Domain.Entities;
using ConsignadoPrivado.Customer.Domain.Enums;

namespace ConsignadoPrivado.Customer.Unit.Domain.Entities.TestData;

public static class CustomerProfileTestData
{
    private static readonly Faker<CustomerProfile> CustomerFaker = new Faker<CustomerProfile>()
        .RuleFor(c => c.Id, f => Guid.NewGuid())
        .RuleFor(c => c.FullName, f => f.Person.FullName)
        .RuleFor(c => c.CPF, f => f.Random.ReplaceNumbers("###########"))
        .RuleFor(c => c.Email, f => f.Internet.Email())
        .RuleFor(c => c.Phone, f => "+55" + f.Random.ReplaceNumbers("##########"))
        .RuleFor(c => c.BirthDate, f => f.Date.Past(30, DateTime.UtcNow.AddYears(-18)))
        .RuleFor(c => c.TotalMargin, f => f.Finance.Amount(5000, 50000))
        .RuleFor(c => c.AvailableMargin, (f, c) => c.TotalMargin)
        .RuleFor(c => c.UsedMargin, 0)
        .RuleFor(c => c.Status, CustomerStatus.Active);

    public static CustomerProfile GenerateValid() => CustomerFaker.Generate();
}
