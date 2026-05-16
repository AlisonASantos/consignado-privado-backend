using AutoMapper;
using ConsignadoPrivado.CreditEngine.Application.CreateCreditAnalysis;
using ConsignadoPrivado.CreditEngine.Domain.Entities;
using ConsignadoPrivado.CreditEngine.Domain.Enums;
using ConsignadoPrivado.CreditEngine.Domain.Repositories;
using ConsignadoPrivado.CreditEngine.Unit.Application.CreateCreditAnalysis.TestData;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using NSubstitute;
using Xunit;

namespace ConsignadoPrivado.CreditEngine.Unit.Application.CreateCreditAnalysis;

public class CreateCreditAnalysisHandlerTests
{
    private readonly ICreditAnalysisRepository _repository;
    private readonly IMapper _mapper;
    private readonly ILogger<CreateCreditAnalysisHandler> _logger;
    private readonly CreateCreditAnalysisHandler _handler;

    public CreateCreditAnalysisHandlerTests()
    {
        _repository = Substitute.For<ICreditAnalysisRepository>();
        _mapper = Substitute.For<IMapper>();
        _logger = Substitute.For<ILogger<CreateCreditAnalysisHandler>>();
        _handler = new CreateCreditAnalysisHandler(_repository, _mapper, _logger);
    }

    [Fact(DisplayName = "Given valid command When creating credit analysis Then returns success")]
    public async Task Handle_ValidRequest_ReturnsSuccess()
    {
        var command = CreateCreditAnalysisHandlerTestData.GenerateValidCommand();
        var analysis = new CreditAnalysis
        {
            Id = Guid.NewGuid(),
            ProposalId = command.ProposalId,
            CustomerId = command.CustomerId,
            Score = command.Score,
            RequestedAmount = command.RequestedAmount,
            BureauConsulted = command.BureauConsulted,
            CustomerCPF = command.CustomerCPF
        };
        var result = new CreateCreditAnalysisResult { Id = analysis.Id, ProposalId = analysis.ProposalId };

        _mapper.Map<CreditAnalysis>(command).Returns(analysis);
        _mapper.Map<CreateCreditAnalysisResult>(analysis).Returns(result);
        _repository.CreateAsync(Arg.Any<CreditAnalysis>(), Arg.Any<CancellationToken>()).Returns(analysis);

        var createResult = await _handler.Handle(command, CancellationToken.None);

        createResult.Should().NotBeNull();
        createResult.Id.Should().Be(analysis.Id);
        await _repository.Received(1).CreateAsync(Arg.Any<CreditAnalysis>(), Arg.Any<CancellationToken>());
    }

    [Fact(DisplayName = "Given invalid command When creating credit analysis Then throws validation exception")]
    public async Task Handle_InvalidRequest_ThrowsValidationException()
    {
        var command = new CreateCreditAnalysisCommand();

        var act = () => _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<FluentValidation.ValidationException>();
    }
}
