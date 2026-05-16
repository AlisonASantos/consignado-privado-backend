using AutoMapper;
using MediatR;
using ConsignadoPrivado.Agreement.Domain.Repositories;

namespace ConsignadoPrivado.Agreement.Application.GetAgreement;

public class GetAgreementHandler : IRequestHandler<GetAgreementCommand, GetAgreementResult>
{
    private readonly IAgreementRepository _repository;
    private readonly IMapper _mapper;

    public GetAgreementHandler(IAgreementRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<GetAgreementResult> Handle(GetAgreementCommand command, CancellationToken cancellationToken)
    {
        var agreement = await _repository.GetByIdAsync(command.Id, cancellationToken);
        if (agreement == null)
            throw new KeyNotFoundException($"Agreement with ID {command.Id} not found");

        return _mapper.Map<GetAgreementResult>(agreement);
    }
}
