using AutoMapper;
using MediatR;
using ConsignadoPrivado.CreditEngine.Domain.Repositories;

namespace ConsignadoPrivado.CreditEngine.Application.GetCreditAnalysis;

public class GetCreditAnalysisHandler : IRequestHandler<GetCreditAnalysisCommand, GetCreditAnalysisResult>
{
    private readonly ICreditAnalysisRepository _repository;
    private readonly IMapper _mapper;

    public GetCreditAnalysisHandler(ICreditAnalysisRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<GetCreditAnalysisResult> Handle(GetCreditAnalysisCommand command, CancellationToken cancellationToken)
    {
        var analysis = await _repository.GetByIdAsync(command.Id, cancellationToken);
        if (analysis == null)
            throw new KeyNotFoundException($"CreditAnalysis with ID {command.Id} not found");

        return _mapper.Map<GetCreditAnalysisResult>(analysis);
    }
}
