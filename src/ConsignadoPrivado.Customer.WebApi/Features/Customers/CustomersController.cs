using AutoMapper;
using ConsignadoPrivado.Common;
using ConsignadoPrivado.Customer.Application.CreateCustomer;
using ConsignadoPrivado.Customer.Application.GetCustomer;
using ConsignadoPrivado.Customer.WebApi.Common;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ConsignadoPrivado.Customer.WebApi.Features.Customers;

[ApiController]
[Route("api/[controller]")]
public class CustomersController : BaseController
{
    private readonly IMediator _mediator;
    private readonly IMapper _mapper;

    public CustomersController(IMediator mediator, IMapper mapper)
    {
        _mediator = mediator;
        _mapper = mapper;
    }

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponseWithData<CreateCustomerResult>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateCustomerCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        return CreatedResponse(result);
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ApiResponseWithData<GetCustomerResult>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var command = new GetCustomerCommand { Id = id };
        var result = await _mediator.Send(command, cancellationToken);
        return OkResponse(result);
    }
}
