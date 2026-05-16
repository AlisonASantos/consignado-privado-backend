using AutoMapper;
using FluentValidation;
using MediatR;
using ConsignadoPrivado.Customer.Domain.Entities;
using ConsignadoPrivado.Customer.Domain.Repositories;
using Microsoft.Extensions.Logging;

namespace ConsignadoPrivado.Customer.Application.CreateCustomer;

public class CreateCustomerHandler : IRequestHandler<CreateCustomerCommand, CreateCustomerResult>
{
    private readonly ICustomerRepository _repository;
    private readonly IMapper _mapper;
    private readonly ILogger<CreateCustomerHandler> _logger;

    public CreateCustomerHandler(ICustomerRepository repository, IMapper mapper, ILogger<CreateCustomerHandler> logger)
    {
        _repository = repository;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<CreateCustomerResult> Handle(CreateCustomerCommand command, CancellationToken cancellationToken)
    {
        var validator = new CreateCustomerCommandValidator();
        var validationResult = await validator.ValidateAsync(command, cancellationToken);

        if (!validationResult.IsValid)
            throw new ValidationException(validationResult.Errors);

        var customer = _mapper.Map<CustomerProfile>(command);
        customer.AvailableMargin = customer.TotalMargin;

        var created = await _repository.CreateAsync(customer, cancellationToken);
        _logger.LogInformation("CustomerRegistered: {CustomerId}, Name: {Name}", created.Id, created.FullName);

        return _mapper.Map<CreateCustomerResult>(created);
    }
}
