using ConsignadoPrivado.Common;
using ConsignadoPrivado.Eligibility.Application.CheckEligibility;
using ConsignadoPrivado.Eligibility.Application.GetEligibility;
using ConsignadoPrivado.Eligibility.WebApi.Common;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ConsignadoPrivado.Eligibility.WebApi.Features.Eligibility;

[ApiController]
[Route("api/[controller]")]
public class EligibilityController : BaseController
{
    private readonly IMediator _mediator;

    public EligibilityController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("check")]
    [ProducesResponseType(typeof(ApiResponseWithData<CheckEligibilityResult>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Check([FromBody] CheckEligibilityCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        return CreatedResponse(result);
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ApiResponseWithData<GetEligibilityResult>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var command = new GetEligibilityCommand { Id = id };
        var result = await _mediator.Send(command, cancellationToken);
        return OkResponse(result);
    }
}
