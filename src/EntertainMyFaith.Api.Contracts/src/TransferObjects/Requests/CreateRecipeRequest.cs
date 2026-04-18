using System.Collections.Immutable;
using Api.Contracts.TransferObjects;

namespace Api.Contracts.Requests;

/// <summary>
/// Attaches existing ingredient to recipe record
/// </summary>
/// <param name="IngredientId">Id of existing ingredient record</param>
/// <param name="Quantity">Quantity of ingredients in provided measurement</param>
/// <param name="Measurement">Measure to define quantity of ingredient</param>
public record AttachIngredientToRecipe(
  string IngredientId,
  int Quantity,
  string Measurement
);

/// <summary>
/// Contains the details of new recipe record
/// </summary>
/// <param name="RecipeName">Name of the recipe</param>
/// <param name="RecipeDescription">Description of the recipe</param>
/// <param name="CookingTime">Approximate time to cook</param>
/// <param name="CuisineId">Id of the cuisine with which recipe is associated</param>
/// <param name="Allergens">Collection of recipe's allergen ids. Those will be validated by existence in the data base.</param>
/// <param name="Ingredients">Collection of recipe's ingredient ids. Those will be validated by existence in the data base.</param>
public record CreateRecipeRequest(
  string RecipeName,
  string RecipeDescription,
  TimeSpan CookingTime,
  string CuisineId,
  IImmutableList<string> Allergens,  
  IImmutableList<AttachIngredientToRecipe> Ingredients  
);
