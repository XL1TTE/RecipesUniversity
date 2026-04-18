using EntertainMyFaith.Api.src.Middlewares.Filters;

namespace Api.Endpoints.Routing;

internal static partial class IRouteBuilderExtensions
{
    internal static void IncludeIngredients(this IEndpointRouteBuilder builder)
    {
        var root = builder.MapGroup("/ingredient");

        root.MapPost("", IngredientEndpoints.CreateIngredient)
            .WithSummary("Create ingredient")
            .WithDescription(
                $"""
                Validates the request and creates a new ingredient record.
                On success, this endpoint will return the created ingredient object.
                """);

        root.MapPatch("{id}", IngredientEndpoints.Patch).AddEndpointFilter<JsonPatchValidationFilter>()
            .WithSummary("Update ingredient")
            .WithDescription(
                $"""
                Applies a JSON Patch document to update an existing ingredient record.
                On success, this endpoint will return the updated ingredient object.
                """);

        root.MapGet("{id}", IngredientEndpoints.GetById)
            .WithSummary("Get ingredient by id")
            .WithDescription(
                $"""
                Tries to find an ingredient with the provided id. If not found, returns NotFound.
                On success, this endpoint will return the ingredient object.
                """);

        root.MapGet("{id}/recipes", IngredientEndpoints.GetRecipes)
            .WithSummary("Get recipes by ingredient")
            .WithDescription(
                """
                Returns all recipes that use the specified ingredient.
                The `include` query parameter allows specifying which navigation properties to include.
                Supported values: `ingredients`, `allergens`.
                Example: `/ingredient/{id}/recipes?include=ingredients,allergens`
                """);

        root.MapGet("", IngredientEndpoints.GetWithPagination)
            .WithSummary("Get ingredients with pagination")
            .WithDescription(
                $"""
                Returns ingredients using pagination with default sorting.
                """);

        root.MapDelete("{id}", IngredientEndpoints.Delete)
            .WithSummary("Delete ingredient")
            .WithDescription(
                $"""
                Searches for the record by id and removes it if found.
                """);
    }
}
