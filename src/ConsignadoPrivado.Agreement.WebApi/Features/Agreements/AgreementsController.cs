using AutoMapper;
using ConsignadoPrivado.Common;
using ConsignadoPrivado.Agreement.Application.CreateAgreement;
using ConsignadoPrivado.Agreement.Application.GetAgreement;
using ConsignadoPrivado.Agreement.WebApi.Common;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ConsignadoPrivado.Agreement.WebApi.Features.Agreements;

[ApiController]
[Route("api/[controller]")]
public class AgreementsController : BaseController
{
    private readonly IMediator _mediator;
    private readonly IMapper _mapper;

    public AgreementsController(IMediator mediator, IMapper mapper)
    {
        _mediator = mediator;
        _mapper = mapper;
    }

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponseWithData<CreateAgreementResult>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateAgreementCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        return CreatedResponse(result);
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ApiResponseWithData<GetAgreementResult>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var command = new GetAgreementCommand { Id = id };
        var result = await _mediator.Send(command, cancellationToken);
        return OkResponse(result);
    }
}
