using AutoMapper;
using FluentValidation;
using MediatR;
using ConsignadoPrivado.Simulation.Domain.Repositories;

namespace ConsignadoPrivado.Simulation.Application.GetSimulation;

public class GetSimulationHandler : IRequestHandler<GetSimulationCommand, GetSimulationResult>
{
    private readonly ISimulationRepository _repository;
    private readonly IMapper _mapper;

    public GetSimulationHandler(ISimulationRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<GetSimulationResult> Handle(GetSimulationCommand command, CancellationToken cancellationToken)
    {
        var simulation = await _repository.GetByIdAsync(command.Id, cancellationToken);
        if (simulation == null)
            throw new KeyNotFoundException($"Simulation with ID {command.Id} not found");

        return _mapper.Map<GetSimulationResult>(simulation);
    }
}
