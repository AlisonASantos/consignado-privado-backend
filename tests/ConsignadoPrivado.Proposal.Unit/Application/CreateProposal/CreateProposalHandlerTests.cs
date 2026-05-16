using AutoMapper;
using ConsignadoPrivado.Proposal.Application.CreateProposal;
using ConsignadoPrivado.Proposal.Domain.Entities;
using ConsignadoPrivado.Proposal.Domain.Enums;
using ConsignadoPrivado.Proposal.Domain.Repositories;
using ConsignadoPrivado.Proposal.Unit.Application.CreateProposal.TestData;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using NSubstitute;
using Xunit;

namespace ConsignadoPrivado.Proposal.Unit.Application.CreateProposal;

public class CreateProposalHandlerTests
{
    private readonly IProposalRepository _repository;
    private readonly IMapper _mapper;
    private readonly ILogger<CreateProposalHandler> _logger;
    private readonly CreateProposalHandler _handler;

    public CreateProposalHandlerTests()
    {
        _repository = Substitute.For<IProposalRepository>();
        _mapper = Substitute.For<IMapper>();
        _logger = Substitute.For<ILogger<CreateProposalHandler>>();
        _handler = new CreateProposalHandler(_repository, _mapper, _logger);
    }

    [Fact(DisplayName = "Given valid command When creating proposal Then returns success")]
    public async Task Handle_ValidRequest_ReturnsSuccess()
    {
        var command = CreateProposalHandlerTestData.GenerateValidCommand();
        var proposal = new CreditProposal
        {
            Id = Guid.NewGuid(),
            CustomerId = command.CustomerId,
            CustomerName = command.CustomerName,
            Status = ProposalStatus.Created
        };
        var result = new CreateProposalResult { Id = proposal.Id, Status = ProposalStatus.Created };

        _mapper.Map<CreditProposal>(command).Returns(proposal);
        _mapper.Map<CreateProposalResult>(proposal).Returns(result);
        _repository.CreateAsync(Arg.Any<CreditProposal>(), Arg.Any<CancellationToken>()).Returns(proposal);

        var createResult = await _handler.Handle(command, CancellationToken.None);

        createResult.Should().NotBeNull();
        createResult.Id.Should().Be(proposal.Id);
        createResult.Status.Should().Be(ProposalStatus.Created);
        await _repository.Received(1).CreateAsync(Arg.Any<CreditProposal>(), Arg.Any<CancellationToken>());
    }

    [Fact(DisplayName = "Given invalid command When creating proposal Then throws validation exception")]
    public async Task Handle_InvalidRequest_ThrowsValidationException()
    {
        var command = new CreateProposalCommand();

        var act = () => _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<FluentValidation.ValidationException>();
    }
}
