using AutoMapper;
using MediatR;
using ConsignadoPrivado.Customer.Domain.Repositories;

namespace ConsignadoPrivado.Customer.Application.GetCustomer;

public class GetCustomerHandler : IRequestHandler<GetCustomerCommand, GetCustomerResult>
{
    private readonly ICustomerRepository _repository;
    private readonly IMapper _mapper;

    public GetCustomerHandler(ICustomerRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<GetCustomerResult> Handle(GetCustomerCommand command, CancellationToken cancellationToken)
    {
        var customer = await _repository.GetByIdAsync(command.Id, cancellationToken);
        if (customer == null)
            throw new KeyNotFoundException($"Customer with ID {command.Id} not found");

        return _mapper.Map<GetCustomerResult>(customer);
    }
}
