using Api.Contracts.TransferObjects;

namespace Api.Contracts.Responses;

internal record struct RecipeCreatedResponse(
    string RecipeId,
    string RecipeName,
    Allergen[] Allergens,
    RecipeIngredient[] Ingredients
);

