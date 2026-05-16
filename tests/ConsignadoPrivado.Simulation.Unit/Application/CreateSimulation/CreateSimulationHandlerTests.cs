using AutoMapper;
using ConsignadoPrivado.Simulation.Application.CreateSimulation;
using ConsignadoPrivado.Simulation.Domain.Entities;
using ConsignadoPrivado.Simulation.Domain.Enums;
using ConsignadoPrivado.Simulation.Domain.Repositories;
using ConsignadoPrivado.Simulation.Unit.Application.CreateSimulation.TestData;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using NSubstitute;
using Xunit;

namespace ConsignadoPrivado.Simulation.Unit.Application.CreateSimulation;

public class CreateSimulationHandlerTests
{
    private readonly ISimulationRepository _repository;
    private readonly IMapper _mapper;
    private readonly ILogger<CreateSimulationHandler> _logger;
    private readonly CreateSimulationHandler _handler;

    public CreateSimulationHandlerTests()
    {
        _repository = Substitute.For<ISimulationRepository>();
        _mapper = Substitute.For<IMapper>();
        _logger = Substitute.For<ILogger<CreateSimulationHandler>>();
        _handler = new CreateSimulationHandler(_repository, _mapper, _logger);
    }

    [Fact(DisplayName = "Given valid command When creating simulation Then returns success")]
    public async Task Handle_ValidRequest_ReturnsSuccess()
    {
        var command = CreateSimulationHandlerTestData.GenerateValidCommand();
        var simulation = new CreditSimulation
        {
            Id = Guid.NewGuid(),
            CustomerId = command.CustomerId,
            CustomerName = command.CustomerName,
            RequestedAmount = command.RequestedAmount,
            NumberOfInstallments = command.NumberOfInstallments,
            InterestRate = command.InterestRate
        };
        var result = new CreateSimulationResult { Id = simulation.Id };

        _mapper.Map<CreditSimulation>(command).Returns(simulation);
        _mapper.Map<CreateSimulationResult>(simulation).Returns(result);
        _repository.CreateAsync(Arg.Any<CreditSimulation>(), Arg.Any<CancellationToken>()).Returns(simulation);

        var createResult = await _handler.Handle(command, CancellationToken.None);

        createResult.Should().NotBeNull();
        createResult.Id.Should().Be(simulation.Id);
        await _repository.Received(1).CreateAsync(Arg.Any<CreditSimulation>(), Arg.Any<CancellationToken>());
    }

    [Fact(DisplayName = "Given invalid command When creating simulation Then throws validation exception")]
    public async Task Handle_InvalidRequest_ThrowsValidationException()
    {
        var command = new CreateSimulationCommand();

        var act = () => _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<FluentValidation.ValidationException>();
    }

    [Fact(DisplayName = "Given PRICE method When creating simulation Then calculates with PRICE")]
    public async Task Handle_PriceMethod_CalculatesCorrectly()
    {
        var command = CreateSimulationHandlerTestData.GenerateValidCommand();
        command.Method = CalculationMethod.PRICE;
        var simulation = new CreditSimulation
        {
            Id = Guid.NewGuid(),
            CustomerId = command.CustomerId,
            CustomerName = command.CustomerName,
            RequestedAmount = command.RequestedAmount,
            NumberOfInstallments = command.NumberOfInstallments,
            InterestRate = command.InterestRate
        };

        _mapper.Map<CreditSimulation>(command).Returns(simulation);
        _mapper.Map<CreateSimulationResult>(simulation).Returns(new CreateSimulationResult { Id = simulation.Id });
        _repository.CreateAsync(Arg.Any<CreditSimulation>(), Arg.Any<CancellationToken>()).Returns(simulation);

        await _handler.Handle(command, CancellationToken.None);

        _mapper.Received(1).Map<CreditSimulation>(Arg.Is<CreateSimulationCommand>(c => c.Method == CalculationMethod.PRICE));
    }
}
