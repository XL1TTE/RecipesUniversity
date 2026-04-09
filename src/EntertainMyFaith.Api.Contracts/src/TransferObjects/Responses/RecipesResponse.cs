using Api.Contracts.TransferObjects;

namespace Api.Contracts.Responses;

internal record struct RecipesResponse(
    RecipeLight[] Recipes
);
