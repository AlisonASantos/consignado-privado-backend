using AutoMapper;
using FluentValidation;
using MediatR;
using ConsignadoPrivado.CreditEngine.Domain.Entities;
using ConsignadoPrivado.CreditEngine.Domain.Repositories;
using Microsoft.Extensions.Logging;

namespace ConsignadoPrivado.CreditEngine.Application.CreateCreditAnalysis;

public class CreateCreditAnalysisHandler : IRequestHandler<CreateCreditAnalysisCommand, CreateCreditAnalysisResult>
{
    private readonly ICreditAnalysisRepository _repository;
    private readonly IMapper _mapper;
    private readonly ILogger<CreateCreditAnalysisHandler> _logger;

    public CreateCreditAnalysisHandler(ICreditAnalysisRepository repository, IMapper mapper, ILogger<CreateCreditAnalysisHandler> logger)
    {
        _repository = repository;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<CreateCreditAnalysisResult> Handle(CreateCreditAnalysisCommand command, CancellationToken cancellationToken)
    {
        var validator = new CreateCreditAnalysisCommandValidator();
        var validationResult = await validator.ValidateAsync(command, cancellationToken);

        if (!validationResult.IsValid)
            throw new ValidationException(validationResult.Errors);

        var analysis = _mapper.Map<CreditAnalysis>(command);
        analysis.Analyze();

        var created = await _repository.CreateAsync(analysis, cancellationToken);
        _logger.LogInformation("CreditAnalysisCompleted: {AnalysisId} for proposal {ProposalId}, Result: {Result}", created.Id, created.ProposalId, created.Result);

        return _mapper.Map<CreateCreditAnalysisResult>(created);
    }
}
