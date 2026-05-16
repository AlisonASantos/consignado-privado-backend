using AutoMapper;
using MediatR;
using ConsignadoPrivado.Proposal.Domain.Repositories;

namespace ConsignadoPrivado.Proposal.Application.GetProposal;

public class GetProposalHandler : IRequestHandler<GetProposalCommand, GetProposalResult>
{
    private readonly IProposalRepository _repository;
    private readonly IMapper _mapper;

    public GetProposalHandler(IProposalRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<GetProposalResult> Handle(GetProposalCommand command, CancellationToken cancellationToken)
    {
        var proposal = await _repository.GetByIdAsync(command.Id, cancellationToken);
        if (proposal == null)
            throw new KeyNotFoundException($"Proposal with ID {command.Id} not found");

        return _mapper.Map<GetProposalResult>(proposal);
    }
}
