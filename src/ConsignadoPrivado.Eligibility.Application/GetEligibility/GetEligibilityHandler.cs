using AutoMapper;
using MediatR;
using ConsignadoPrivado.Eligibility.Domain.Repositories;
using Microsoft.Extensions.Logging;

namespace ConsignadoPrivado.Eligibility.Application.GetEligibility;

public class GetEligibilityHandler : IRequestHandler<GetEligibilityCommand, GetEligibilityResult>
{
    private readonly IEligibilityRepository _repository;
    private readonly IMapper _mapper;
    private readonly ILogger<GetEligibilityHandler> _logger;

    public GetEligibilityHandler(IEligibilityRepository repository, IMapper mapper, ILogger<GetEligibilityHandler> logger)
    {
        _repository = repository;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<GetEligibilityResult> Handle(GetEligibilityCommand command, CancellationToken cancellationToken)
    {
        var eligibilityCheck = await _repository.GetByIdAsync(command.Id, cancellationToken);

        if (eligibilityCheck == null)
            throw new KeyNotFoundException($"Verificação de elegibilidade com ID {command.Id} não encontrada");

        _logger.LogInformation("EligibilityRetrieved: {Id}", eligibilityCheck.Id);

        return _mapper.Map<GetEligibilityResult>(eligibilityCheck);
    }
}
