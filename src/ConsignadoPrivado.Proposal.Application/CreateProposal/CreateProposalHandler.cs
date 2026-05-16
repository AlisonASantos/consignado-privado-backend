using AutoMapper;
using FluentValidation;
using MediatR;
using ConsignadoPrivado.Proposal.Domain.Entities;
using ConsignadoPrivado.Proposal.Domain.Repositories;
using Microsoft.Extensions.Logging;

namespace ConsignadoPrivado.Proposal.Application.CreateProposal;

public class CreateProposalHandler : IRequestHandler<CreateProposalCommand, CreateProposalResult>
{
    private readonly IProposalRepository _repository;
    private readonly IMapper _mapper;
    private readonly ILogger<CreateProposalHandler> _logger;

    public CreateProposalHandler(IProposalRepository repository, IMapper mapper, ILogger<CreateProposalHandler> logger)
    {
        _repository = repository;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<CreateProposalResult> Handle(CreateProposalCommand command, CancellationToken cancellationToken)
    {
        var validator = new CreateProposalCommandValidator();
        var validationResult = await validator.ValidateAsync(command, cancellationToken);

        if (!validationResult.IsValid)
            throw new ValidationException(validationResult.Errors);

        var proposal = _mapper.Map<CreditProposal>(command);
        var created = await _repository.CreateAsync(proposal, cancellationToken);

        _logger.LogInformation("ProposalCreated: {ProposalId} for customer {CustomerId}", created.Id, created.CustomerId);

        return _mapper.Map<CreateProposalResult>(created);
    }
}
