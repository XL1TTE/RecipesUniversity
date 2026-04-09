
namespace Api.Middlewares;

internal class ExceptionToInternalErrorMiddleware(RequestDelegate next, ILogger<ExceptionToInternalErrorMiddleware> logger)
{
    public async Task Invoke(HttpContext ctx)
    {
        try
        {
            await next(ctx);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unhandled exception");
            
            ctx.Response.StatusCode = StatusCodes.Status500InternalServerError;
            ctx.Response.ContentType = "application/json";
            var payload = new { error = "InternalServerError" };
            await ctx.Response.WriteAsync(System.Text.Json.JsonSerializer.Serialize(payload));
        }
    }
}
