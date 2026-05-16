using Bogus;
using ConsignadoPrivado.Customer.Application.CreateCustomer;

namespace ConsignadoPrivado.Customer.Unit.Application.CreateCustomer.TestData;

public static class CreateCustomerHandlerTestData
{
    private static readonly Faker<CreateCustomerCommand> CommandFaker = new Faker<CreateCustomerCommand>()
        .RuleFor(c => c.FullName, f => f.Person.FullName)
        .RuleFor(c => c.CPF, f => f.Random.ReplaceNumbers("###########"))
        .RuleFor(c => c.Email, f => f.Internet.Email())
        .RuleFor(c => c.Phone, f => "+55" + f.Random.ReplaceNumbers("##########"))
        .RuleFor(c => c.BirthDate, f => f.Date.Past(30, DateTime.UtcNow.AddYears(-18)))
        .RuleFor(c => c.TotalMargin, f => f.Finance.Amount(5000, 50000));

    public static CreateCustomerCommand GenerateValidCommand() => CommandFaker.Generate();
}
