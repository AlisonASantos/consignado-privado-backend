using AutoMapper;
using ConsignadoPrivado.Eligibility.Application.CheckEligibility;
using ConsignadoPrivado.Eligibility.Domain.Entities;
using ConsignadoPrivado.Eligibility.Domain.Enums;
using ConsignadoPrivado.Eligibility.Domain.Repositories;
using ConsignadoPrivado.Eligibility.Unit.Application.CheckEligibility.TestData;
using FluentAssertions;
using FluentValidation;
using Microsoft.Extensions.Logging;
using NSubstitute;
using Xunit;

namespace ConsignadoPrivado.Eligibility.Unit.Application.CheckEligibility;

public class CheckEligibilityHandlerTests
{
    private readonly IEligibilityRepository _repository;
    private readonly IMapper _mapper;
    private readonly ILogger<CheckEligibilityHandler> _logger;
    private readonly CheckEligibilityHandler _handler;

    public CheckEligibilityHandlerTests()
    {
        _repository = Substitute.For<IEligibilityRepository>();
        _mapper = Substitute.For<IMapper>();
        _logger = Substitute.For<ILogger<CheckEligibilityHandler>>();
        _handler = new CheckEligibilityHandler(_repository, _mapper, _logger);
    }

    [Fact(DisplayName = "Given valid command When handling Then returns eligible result")]
    public async Task Handle_ValidCommand_ReturnsEligible()
    {
        var command = CheckEligibilityHandlerTestData.GenerateValidCommand();
        var eligibilityCheck = new EligibilityCheck
        {
            Id = Guid.NewGuid(),
            CustomerId = command.CustomerId,
            AgreementId = command.AgreementId,
            Status = EligibilityStatus.Eligible
        };
        var expectedResult = new CheckEligibilityResult
        {
            Id = eligibilityCheck.Id,
            Status = EligibilityStatus.Eligible,
            IsEligible = true
        };

        _mapper.Map<EligibilityCheck>(command).Returns(eligibilityCheck);
        _mapper.Map<CheckEligibilityResult>(Arg.Any<EligibilityCheck>()).Returns(expectedResult);
        _repository.CreateAsync(Arg.Any<EligibilityCheck>(), Arg.Any<CancellationToken>())
            .Returns(callInfo => callInfo.Arg<EligibilityCheck>());

        var result = await _handler.Handle(command, CancellationToken.None);

        result.Should().NotBeNull();
        result.Status.Should().Be(EligibilityStatus.Eligible);
        result.IsEligible.Should().BeTrue();
    }

    [Fact(DisplayName = "Given invalid command When handling Then throws ValidationException")]
    public async Task Handle_InvalidCommand_ThrowsValidation()
    {
        var command = CheckEligibilityHandlerTestData.GenerateInvalidCommand();

        var act = () => _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<ValidationException>();
    }

    [Fact(DisplayName = "Given valid command When handling Then saves to repository")]
    public async Task Handle_ValidCommand_SavesRepository()
    {
        var command = CheckEligibilityHandlerTestData.GenerateValidCommand();
        var eligibilityCheck = new EligibilityCheck { Id = Guid.NewGuid(), CustomerId = command.CustomerId };
        var expectedResult = new CheckEligibilityResult { Id = eligibilityCheck.Id };

        _mapper.Map<EligibilityCheck>(command).Returns(eligibilityCheck);
        _mapper.Map<CheckEligibilityResult>(Arg.Any<EligibilityCheck>()).Returns(expectedResult);
        _repository.CreateAsync(Arg.Any<EligibilityCheck>(), Arg.Any<CancellationToken>())
            .Returns(callInfo => callInfo.Arg<EligibilityCheck>());

        await _handler.Handle(command, CancellationToken.None);

        await _repository.Received(1).CreateAsync(Arg.Any<EligibilityCheck>(), Arg.Any<CancellationToken>());
    }
}
