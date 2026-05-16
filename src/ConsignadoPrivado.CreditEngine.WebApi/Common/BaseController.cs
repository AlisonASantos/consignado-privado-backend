using ConsignadoPrivado.Common;
using Microsoft.AspNetCore.Mvc;

namespace ConsignadoPrivado.CreditEngine.WebApi.Common;

[Route("api/[controller]")]
[ApiController]
public class BaseController : ControllerBase
{
    protected IActionResult OkResponse<T>(T data, string message = "Operação realizada com sucesso") =>
        Ok(new ApiResponseWithData<T> { Data = data, Success = true, Message = message });

    protected IActionResult CreatedResponse<T>(T data, string message = "Recurso criado com sucesso") =>
        StatusCode(201, new ApiResponseWithData<T> { Data = data, Success = true, Message = message });

    protected IActionResult BadRequestResponse(string message) =>
        BadRequest(new ApiResponse { Message = message, Success = false });

    protected IActionResult NotFoundResponse(string message = "Recurso não encontrado") =>
        NotFound(new ApiResponse { Message = message, Success = false });
}
