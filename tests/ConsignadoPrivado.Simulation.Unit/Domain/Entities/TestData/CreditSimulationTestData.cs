using Bogus;
using ConsignadoPrivado.Simulation.Domain.Entities;
using ConsignadoPrivado.Simulation.Domain.Enums;

namespace ConsignadoPrivado.Simulation.Unit.Domain.Entities.TestData;

public static class CreditSimulationTestData
{
    private static readonly Faker<CreditSimulation> SimulationFaker = new Faker<CreditSimulation>()
        .RuleFor(s => s.Id, f => Guid.NewGuid())
        .RuleFor(s => s.CustomerId, f => Guid.NewGuid())
        .RuleFor(s => s.CustomerName, f => f.Person.FullName)
        .RuleFor(s => s.RequestedAmount, f => f.Finance.Amount(1000, 100000))
        .RuleFor(s => s.NumberOfInstallments, f => f.Random.Int(6, 84))
        .RuleFor(s => s.InterestRate, f => f.Random.Decimal(0.5m, 2.5m))
        .RuleFor(s => s.Status, SimulationStatus.Created);

    public static CreditSimulation GenerateValid() => SimulationFaker.Generate();

    public static CreditSimulation GenerateInvalid() => new()
    {
        CustomerName = "",
        RequestedAmount = 0,
        NumberOfInstallments = 0,
        InterestRate = 0
    };
}
