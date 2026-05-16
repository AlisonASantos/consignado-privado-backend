using AutoMapper;
using ConsignadoPrivado.Common;
using ConsignadoPrivado.Proposal.Application.CreateProposal;
using ConsignadoPrivado.Proposal.Application.GetProposal;
using ConsignadoPrivado.Proposal.WebApi.Common;
using ConsignadoPrivado.Proposal.WebApi.Features.Proposals.CreateProposal;
using ConsignadoPrivado.Proposal.WebApi.Features.Proposals.GetProposal;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ConsignadoPrivado.Proposal.WebApi.Features.Proposals;

[ApiController]
[Route("api/[controller]")]
public class ProposalsController : BaseController
{
    private readonly IMediator _mediator;
    private readonly IMapper _mapper;

    public ProposalsController(IMediator mediator, IMapper mapper)
    {
        _mediator = mediator;
        _mapper = mapper;
    }

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponseWithData<CreateProposalResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateProposalRequest request, CancellationToken cancellationToken)
    {
        var command = _mapper.Map<CreateProposalCommand>(request);
        var result = await _mediator.Send(command, cancellationToken);
        var response = _mapper.Map<CreateProposalResponse>(result);
        return CreatedResponse(response);
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ApiResponseWithData<GetProposalResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var command = new GetProposalCommand { Id = id };
        var result = await _mediator.Send(command, cancellationToken);
        var response = _mapper.Map<GetProposalResponse>(result);
        return OkResponse(response);
    }
}
