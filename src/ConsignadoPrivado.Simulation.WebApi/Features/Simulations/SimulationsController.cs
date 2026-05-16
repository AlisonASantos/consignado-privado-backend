using AutoMapper;
using ConsignadoPrivado.Common;
using ConsignadoPrivado.Simulation.Application.CreateSimulation;
using ConsignadoPrivado.Simulation.Application.GetSimulation;
using ConsignadoPrivado.Simulation.WebApi.Common;
using ConsignadoPrivado.Simulation.WebApi.Features.Simulations.CreateSimulation;
using ConsignadoPrivado.Simulation.WebApi.Features.Simulations.GetSimulation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ConsignadoPrivado.Simulation.WebApi.Features.Simulations;

[ApiController]
[Route("api/[controller]")]
public class SimulationsController : BaseController
{
    private readonly IMediator _mediator;
    private readonly IMapper _mapper;

    public SimulationsController(IMediator mediator, IMapper mapper)
    {
        _mediator = mediator;
        _mapper = mapper;
    }

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponseWithData<CreateSimulationResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateSimulationRequest request, CancellationToken cancellationToken)
    {
        var command = _mapper.Map<CreateSimulationCommand>(request);
        var result = await _mediator.Send(command, cancellationToken);
        var response = _mapper.Map<CreateSimulationResponse>(result);
        return CreatedResponse(response);
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ApiResponseWithData<GetSimulationResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var command = new GetSimulationCommand { Id = id };
        var result = await _mediator.Send(command, cancellationToken);
        var response = _mapper.Map<GetSimulationResponse>(result);
        return OkResponse(response);
    }
}
