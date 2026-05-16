using AutoMapper;
using FluentValidation;
using MediatR;
using ConsignadoPrivado.Eligibility.Domain.Entities;
using ConsignadoPrivado.Eligibility.Domain.Repositories;
using Microsoft.Extensions.Logging;

namespace ConsignadoPrivado.Eligibility.Application.CheckEligibility;

public class CheckEligibilityHandler : IRequestHandler<CheckEligibilityCommand, CheckEligibilityResult>
{
    private readonly IEligibilityRepository _repository;
    private readonly IMapper _mapper;
    private readonly ILogger<CheckEligibilityHandler> _logger;

    public CheckEligibilityHandler(IEligibilityRepository repository, IMapper mapper, ILogger<CheckEligibilityHandler> logger)
    {
        _repository = repository;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<CheckEligibilityResult> Handle(CheckEligibilityCommand command, CancellationToken cancellationToken)
    {
        var validator = new CheckEligibilityValidator();
        var validationResult = await validator.ValidateAsync(command, cancellationToken);

        if (!validationResult.IsValid)
            throw new ValidationException(validationResult.Errors);

        var eligibilityCheck = _mapper.Map<EligibilityCheck>(command);
        eligibilityCheck.Evaluate();

        var created = await _repository.CreateAsync(eligibilityCheck, cancellationToken);

        _logger.LogInformation(
            "EligibilityChecked: {Id}, Customer: {CustomerId}, Status: {Status}, Reason: {Reason}",
            created.Id, created.CustomerId, created.Status, created.Reason);

        return _mapper.Map<CheckEligibilityResult>(created);
    }
}
