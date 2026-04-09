using System.Collections.Immutable;
using Api.Contracts.TransferObjects;

namespace Api.Contracts.Requests;

internal record AttachIngredientToRecipe(
  string IngredientId,
  int Quantity,
  Measurement Measurement
);

internal record CreateRecipeRequest(
  string RecipeName,
  string CuisineId,
  IImmutableList<string> Allergens,  
  IImmutableList<AttachIngredientToRecipe> Ingredients  
);
