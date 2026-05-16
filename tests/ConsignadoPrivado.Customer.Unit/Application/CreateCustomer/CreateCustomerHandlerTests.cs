using AutoMapper;
using ConsignadoPrivado.Customer.Application.CreateCustomer;
using ConsignadoPrivado.Customer.Domain.Entities;
using ConsignadoPrivado.Customer.Domain.Repositories;
using ConsignadoPrivado.Customer.Unit.Application.CreateCustomer.TestData;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using NSubstitute;
using Xunit;

namespace ConsignadoPrivado.Customer.Unit.Application.CreateCustomer;

public class CreateCustomerHandlerTests
{
    private readonly ICustomerRepository _repository;
    private readonly IMapper _mapper;
    private readonly ILogger<CreateCustomerHandler> _logger;
    private readonly CreateCustomerHandler _handler;

    public CreateCustomerHandlerTests()
    {
        _repository = Substitute.For<ICustomerRepository>();
        _mapper = Substitute.For<IMapper>();
        _logger = Substitute.For<ILogger<CreateCustomerHandler>>();
        _handler = new CreateCustomerHandler(_repository, _mapper, _logger);
    }

    [Fact(DisplayName = "Given valid command When creating customer Then returns success")]
    public async Task Handle_ValidRequest_ReturnsSuccess()
    {
        var command = CreateCustomerHandlerTestData.GenerateValidCommand();
        var customer = new CustomerProfile
        {
            Id = Guid.NewGuid(),
            FullName = command.FullName,
            CPF = command.CPF,
            TotalMargin = command.TotalMargin,
            AvailableMargin = command.TotalMargin
        };
        var result = new CreateCustomerResult { Id = customer.Id, FullName = customer.FullName };

        _mapper.Map<CustomerProfile>(command).Returns(customer);
        _mapper.Map<CreateCustomerResult>(customer).Returns(result);
        _repository.CreateAsync(Arg.Any<CustomerProfile>(), Arg.Any<CancellationToken>()).Returns(customer);

        var createResult = await _handler.Handle(command, CancellationToken.None);

        createResult.Should().NotBeNull();
        createResult.Id.Should().Be(customer.Id);
        await _repository.Received(1).CreateAsync(Arg.Any<CustomerProfile>(), Arg.Any<CancellationToken>());
    }

    [Fact(DisplayName = "Given invalid command When creating customer Then throws validation exception")]
    public async Task Handle_InvalidRequest_ThrowsValidationException()
    {
        var command = new CreateCustomerCommand();

        var act = () => _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<FluentValidation.ValidationException>();
    }
}
