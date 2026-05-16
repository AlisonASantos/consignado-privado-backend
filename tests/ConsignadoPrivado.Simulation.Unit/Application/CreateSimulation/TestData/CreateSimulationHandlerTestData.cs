using Bogus;
using ConsignadoPrivado.Simulation.Application.CreateSimulation;
using ConsignadoPrivado.Simulation.Domain.Enums;

namespace ConsignadoPrivado.Simulation.Unit.Application.CreateSimulation.TestData;

public static class CreateSimulationHandlerTestData
{
    private static readonly Faker<CreateSimulationCommand> CommandFaker = new Faker<CreateSimulationCommand>()
        .RuleFor(c => c.CustomerId, f => Guid.NewGuid())
        .RuleFor(c => c.CustomerName, f => f.Person.FullName)
        .RuleFor(c => c.RequestedAmount, f => f.Finance.Amount(1000, 100000))
        .RuleFor(c => c.NumberOfInstallments, f => f.Random.Int(6, 84))
        .RuleFor(c => c.InterestRate, f => Math.Round(f.Random.Decimal(0.5m, 2.5m), 4))
        .RuleFor(c => c.Method, CalculationMethod.PRICE);

    public static CreateSimulationCommand GenerateValidCommand() => CommandFaker.Generate();
}
