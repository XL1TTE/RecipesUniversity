using Api.Endpoints.Recepies;

namespace Api.Endpoints.Routing;

internal static partial class IRouteBuilderExtensions
{
    internal static void IncludeRecepies(this IEndpointRouteBuilder builder)
    {
        var root = builder.MapGroup("/recipe");

        root.MapPost("", RecipeEndpoints.CreateRecipe)
            .WithSummary("Create recipe")
            .WithDescription(
                $"""
                Validates the request, and creates new recipe record if request is valid.
                On success, this endpoint will return full recipe model with all navigation properties.
                """);

        root.MapGet("{id}", RecipeEndpoints.GetById)
            .WithSummary("Get recipe by id")
            .WithDescription(
                $"""
                Tries to find recipe with provided id. If not found any, returns BadRequest.
                On success, this endpoint will return full recipe model with all navigation properties.
                """);

        root.MapGet("filter", RecipeEndpoints.GetWithFilters)
            .WithSummary("Filter recipe")
            .WithDescription(
                $"""
                Search recipes that matches specified filters.
                On success, this endpoint will return light recipe model without navigation properties.
                """);

        root.MapGet("", RecipeEndpoints.GetWithPagination)
            .WithSummary("Get with pagination")
            .WithDescription(
                $"""
                Returns recipes, using pagination. Alow to specify sorting order of recipes in result.
                On success, this endpoint will return light recipe models without navigation properties.
                """);

        root.MapDelete("{id}", RecipeEndpoints.Delete)
            .WithSummary("Delete recipe")
            .WithDescription(
                $"""
                Searchs for the record by id and remove it if found any.
                """);

        root.MapPost("/generate", RecipeEndpoints.GenerateRecipe)
            .WithSummary("Generate recipe")
            .WithDescription(
                $"""
                Ask ai agent to try generate recipe from your prompt
                """);
    }
}
