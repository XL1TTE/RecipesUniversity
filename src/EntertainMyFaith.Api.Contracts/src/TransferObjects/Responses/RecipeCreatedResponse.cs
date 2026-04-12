using Api.Contracts.TransferObjects;

namespace Api.Contracts.Responses;

/// <summary>
/// Response type, containing craeted recipe details
/// </summary>
/// <param name="RecipeId">Id attached to created recipe record</param>
/// <param name="RecipeName">Recipe name</param>
/// <param name="Allergens">Allergens attached to the recipe</param>
/// <param name="Ingredients">Ingredients attached to the recipe</param>
public record struct RecipeCreatedResponse(
    string RecipeId,
    string RecipeName,
    Allergen[] Allergens,
    RecipeIngredient[] Ingredients
);

