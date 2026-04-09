using Api.Endpoints.Recepies;

namespace Api.Endpoints.Routing;

internal static partial class IRouteBuilderExtensions
{
    internal static void IncludeRecepies(this IEndpointRouteBuilder builder)
    {
        var root = builder.MapGroup("/recipe");

        root.MapPost("", RecipeEndpoints.CreateRecipe);
        root.MapGet("{id}", RecipeEndpoints.GetById);
        root.MapGet("", RecipeEndpoints.GetWithPagination);
        root.MapDelete("{id}", RecipeEndpoints.Delete);
    }
}
