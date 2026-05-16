using AutoMapper;
using FluentValidation;
using MediatR;
using ConsignadoPrivado.Agreement.Domain.Entities;
using ConsignadoPrivado.Agreement.Domain.Repositories;
using Microsoft.Extensions.Logging;

namespace ConsignadoPrivado.Agreement.Application.CreateAgreement;

public class CreateAgreementHandler : IRequestHandler<CreateAgreementCommand, CreateAgreementResult>
{
    private readonly IAgreementRepository _repository;
    private readonly IMapper _mapper;
    private readonly ILogger<CreateAgreementHandler> _logger;

    public CreateAgreementHandler(IAgreementRepository repository, IMapper mapper, ILogger<CreateAgreementHandler> logger)
    {
        _repository = repository;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<CreateAgreementResult> Handle(CreateAgreementCommand command, CancellationToken cancellationToken)
    {
        var validator = new CreateAgreementCommandValidator();
        var validationResult = await validator.ValidateAsync(command, cancellationToken);

        if (!validationResult.IsValid)
            throw new ValidationException(validationResult.Errors);

        var agreement = _mapper.Map<CorporateAgreement>(command);

        var created = await _repository.CreateAsync(agreement, cancellationToken);
        _logger.LogInformation("AgreementCreated: {AgreementId}, Company: {Company}", created.Id, created.CompanyName);

        return _mapper.Map<CreateAgreementResult>(created);
    }
}
