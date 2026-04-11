using EntertainMyFaith.Api.src.Middlewares.Filters;

namespace Api.Endpoints.Routing;

internal static partial class IRouteBuilderExtensions
{
    internal static void IncludeIngredients(this IEndpointRouteBuilder builder)
    {
        var root = builder.MapGroup("/ingredient");

        root.MapPost("", IngredientEndpoints.CreateIngredient);
        root.MapPatch("{id}", IngredientEndpoints.Patch).AddEndpointFilter<JsonPatchValidationFilter>();
        root.MapGet("{id}", IngredientEndpoints.GetById);
        root.MapGet("", IngredientEndpoints.GetWithPagination);
        root.MapDelete("{id}", IngredientEndpoints.Delete);
    }
}
