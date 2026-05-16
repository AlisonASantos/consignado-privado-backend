using AutoMapper;
using ConsignadoPrivado.Common;
using ConsignadoPrivado.CreditEngine.Application.CreateCreditAnalysis;
using ConsignadoPrivado.CreditEngine.Application.GetCreditAnalysis;
using ConsignadoPrivado.CreditEngine.WebApi.Common;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ConsignadoPrivado.CreditEngine.WebApi.Features.CreditAnalyses;

[ApiController]
[Route("api/[controller]")]
public class CreditAnalysesController : BaseController
{
    private readonly IMediator _mediator;
    private readonly IMapper _mapper;

    public CreditAnalysesController(IMediator mediator, IMapper mapper)
    {
        _mediator = mediator;
        _mapper = mapper;
    }

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponseWithData<CreateCreditAnalysisResult>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateCreditAnalysisCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        return CreatedResponse(result);
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ApiResponseWithData<GetCreditAnalysisResult>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var command = new GetCreditAnalysisCommand { Id = id };
        var result = await _mediator.Send(command, cancellationToken);
        return OkResponse(result);
    }
}
