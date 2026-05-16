using AutoMapper;
using FluentValidation;
using MediatR;
using ConsignadoPrivado.Simulation.Domain.Entities;
using ConsignadoPrivado.Simulation.Domain.Enums;
using ConsignadoPrivado.Simulation.Domain.Repositories;
using Microsoft.Extensions.Logging;

namespace ConsignadoPrivado.Simulation.Application.CreateSimulation;

public class CreateSimulationHandler : IRequestHandler<CreateSimulationCommand, CreateSimulationResult>
{
    private readonly ISimulationRepository _repository;
    private readonly IMapper _mapper;
    private readonly ILogger<CreateSimulationHandler> _logger;

    public CreateSimulationHandler(ISimulationRepository repository, IMapper mapper, ILogger<CreateSimulationHandler> logger)
    {
        _repository = repository;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<CreateSimulationResult> Handle(CreateSimulationCommand command, CancellationToken cancellationToken)
    {
        var validator = new CreateSimulationCommandValidator();
        var validationResult = await validator.ValidateAsync(command, cancellationToken);

        if (!validationResult.IsValid)
            throw new ValidationException(validationResult.Errors);

        var simulation = _mapper.Map<CreditSimulation>(command);

        if (command.Method == CalculationMethod.SAC)
            simulation.CalculateSAC();
        else
            simulation.CalculatePrice();

        var created = await _repository.CreateAsync(simulation, cancellationToken);
        _logger.LogInformation("SimulationCreated: {SimulationId} for customer {CustomerId}, Amount: {Amount}", created.Id, created.CustomerId, created.RequestedAmount);

        return _mapper.Map<CreateSimulationResult>(created);
    }
}
