using EShop.Application.Common;
using Microsoft.AspNetCore.Mvc;

namespace EShop.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class BaseApiController : ControllerBase
{
    protected ActionResult HandleResult<T>(Result<T> result)
    {
        if (result == null)
            return BadRequest(Result<T>.Failure(new List<string> { "Result is null" }));

        if (result.IsSuccess && result.Value != null)
            return Ok(result);

        if (result.IsSuccess && result.Value == null)
            return BadRequest(Result<T>.Failure(new List<string> { "Not found" }));

        if (!result.IsSuccess && (result.Errors == null || !result.Errors.Any()))
            result = Result<T>.Failure(["Unknown error"]);

        return BadRequest(result);
    }
}
