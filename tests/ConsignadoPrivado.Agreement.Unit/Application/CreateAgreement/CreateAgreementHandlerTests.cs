using AutoMapper;
using ConsignadoPrivado.Agreement.Application.CreateAgreement;
using ConsignadoPrivado.Agreement.Domain.Entities;
using ConsignadoPrivado.Agreement.Domain.Repositories;
using ConsignadoPrivado.Agreement.Unit.Application.CreateAgreement.TestData;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using NSubstitute;
using Xunit;

namespace ConsignadoPrivado.Agreement.Unit.Application.CreateAgreement;

public class CreateAgreementHandlerTests
{
    private readonly IAgreementRepository _repository;
    private readonly IMapper _mapper;
    private readonly ILogger<CreateAgreementHandler> _logger;
    private readonly CreateAgreementHandler _handler;

    public CreateAgreementHandlerTests()
    {
        _repository = Substitute.For<IAgreementRepository>();
        _mapper = Substitute.For<IMapper>();
        _logger = Substitute.For<ILogger<CreateAgreementHandler>>();
        _handler = new CreateAgreementHandler(_repository, _mapper, _logger);
    }

    [Fact(DisplayName = "Given valid command When creating agreement Then returns success")]
    public async Task Handle_ValidRequest_ReturnsSuccess()
    {
        var command = CreateAgreementHandlerTestData.GenerateValidCommand();
        var agreement = new CorporateAgreement
        {
            Id = Guid.NewGuid(),
            CompanyName = command.CompanyName,
            CNPJ = command.CNPJ
        };
        var result = new CreateAgreementResult { Id = agreement.Id, CompanyName = agreement.CompanyName };

        _mapper.Map<CorporateAgreement>(command).Returns(agreement);
        _mapper.Map<CreateAgreementResult>(agreement).Returns(result);
        _repository.CreateAsync(Arg.Any<CorporateAgreement>(), Arg.Any<CancellationToken>()).Returns(agreement);

        var createResult = await _handler.Handle(command, CancellationToken.None);

        createResult.Should().NotBeNull();
        createResult.Id.Should().Be(agreement.Id);
        await _repository.Received(1).CreateAsync(Arg.Any<CorporateAgreement>(), Arg.Any<CancellationToken>());
    }

    [Fact(DisplayName = "Given invalid command When creating agreement Then throws validation exception")]
    public async Task Handle_InvalidRequest_ThrowsValidationException()
    {
        var command = new CreateAgreementCommand();

        var act = () => _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<FluentValidation.ValidationException>();
    }
}
