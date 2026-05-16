using FluentValidation;

namespace ConsignadoPrivado.Simulation.Application.CreateSimulation;

public class CreateSimulationCommandValidator : AbstractValidator<CreateSimulationCommand>
{
    public CreateSimulationCommandValidator()
    {
        RuleFor(c => c.CustomerId).NotEmpty();
        RuleFor(c => c.CustomerName).NotEmpty().Length(3, 200);
        RuleFor(c => c.RequestedAmount).InclusiveBetween(1000m, 100000m);
        RuleFor(c => c.NumberOfInstallments).InclusiveBetween(6, 84);
        RuleFor(c => c.InterestRate).GreaterThan(0).LessThanOrEqualTo(5m);
    }
}
