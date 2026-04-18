using Api.Contracts.TransferObjects;

namespace Api.Contracts.Responses;

/// <summary>
/// Response type, containing created recipe details
/// </summary>
/// <param name="RecipeId">Id attached to created recipe record</param>
/// <param name="RecipeName">Recipe name</param>
/// <param name="RecipeDescription">Description of the recipe</param>
/// <param name="CookingTime">Approximate time to cook recipe</param>
/// <param name="Allergens">Allergens attached to the recipe</param>
/// <param name="Ingredients">Ingredients attached to the recipe</param>
public record struct RecipeCreatedResponse(
    string RecipeId,
    string RecipeName,
    string RecipeDescription,
    TimeSpan CookingTime,
    Allergen[] Allergens,
    RecipeIngredient[] Ingredients
);

