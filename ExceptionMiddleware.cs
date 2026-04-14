namespace Demo.API;
using Demo.API.Models;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;

    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task Invoke(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Business error occurred");

            var response = Demo.API.Models.ApiResponse<string>.Failure(
                ex.Message,
                context.TraceIdentifier
            );

            context.Response.StatusCode = 400;
            await context.Response.WriteAsJsonAsync(response);
        }
        // catch (Exception ex)
        // {
        //     _logger.LogError(ex, "Unhandled exception");

        //     var response = ApiResponse<string>.Failure(
        //         "Failed to process your request",
        //         context.TraceIdentifier
        //     );

        //     context.Response.StatusCode = 500;
        //     await context.Response.WriteAsJsonAsync(response);
        // }
    }

}