using Api.Endpoints.Recipes;

namespace Api.Endpoints.Routing;

internal static partial class IRouteBuilderExtensions
{
    internal static void IncludeRecipes(this IEndpointRouteBuilder builder)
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

        root.MapGet("", RecipeEndpoints.GetWithPagination)
            .WithSummary("Get recipes")
            .WithDescription(
                $"""
                Returns recipes using pagination and optional filtering/sorting.
                
                Filter parameter format: 'key:value|key:value'
                Supported keys:
                - name: search in recipe name (e.g., name:pasta)
                - ingredients: search for recipes containing specific ingredients, comma separated (e.g., ingredients:tomato,basil)
                
                Example: filter=name:pasta|ingredients:tomato,basil&skip=0&take=10&sort=name
                
                On success, this endpoint will return light recipe models without navigation properties.
                """);

        root.MapPatch("{id}", RecipeEndpoints.Patch)
            .WithSummary("Update recipe")
            .WithDescription(
                $"""
                Updates recipe record using JSON Patch. Only author can update the recipe.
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
