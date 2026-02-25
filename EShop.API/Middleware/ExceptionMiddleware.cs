using EShop.Application.Common;
using System.Net;
using System.Text.Json;

namespace EShop.API.Middleware;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;
    private readonly IHostEnvironment _env;

    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger, IHostEnvironment env)
    {
        _next = next;
        _logger = logger;
        _env = env;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try { await _next(context); }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

            var response = _env.IsDevelopment()
                ? new Result<string> { IsSuccess = false, Errors = new List<string> { ex.Message + ex.StackTrace } }
                : new Result<string> { IsSuccess = false, Errors = new List<string> { "Internal Server Error" } };

            await context.Response.WriteAsync(JsonSerializer.Serialize(response));
        }
    }
}