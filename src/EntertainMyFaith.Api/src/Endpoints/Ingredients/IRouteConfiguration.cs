namespace Api.Endpoints.Routing;

internal static partial class IRouteBuilderExtensions
{
    internal static void IncludeIngredients(this IEndpointRouteBuilder builder)
    {
        var root = builder.MapGroup("/ingredient");

        root.MapPost("", IngredientEndpoints.CreateIngredient);
        root.MapGet("{id}", IngredientEndpoints.GetById);
        root.MapGet("", IngredientEndpoints.GetWithPagination);
        root.MapDelete("{id}", IngredientEndpoints.Delete);
    }
}
