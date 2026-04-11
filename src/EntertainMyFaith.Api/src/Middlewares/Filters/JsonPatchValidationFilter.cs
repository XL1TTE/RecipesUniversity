using Microsoft.AspNetCore.JsonPatch.SystemTextJson.Exceptions;

namespace EntertainMyFaith.Api.src.Middlewares.Filters;

public class JsonPatchValidationFilter : IEndpointFilter
{
    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        try
        {
            return await next(context);
        }
        catch (JsonPatchException ex)
        {
            return Results.BadRequest(new
            {
                error = "Invalid JSON Patch operation",
                message = ex.Message,
                timestamp = DateTime.UtcNow
            });
        }
    }
}
