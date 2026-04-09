namespace Api.Contracts.TransferObjects;

internal record struct RecipeLight(string Id, string RecipeName);

internal record struct RecipeExtended(
    string Id,
    string RecipeName,
    Allergen[] Allergens,
    RecipeIngredient[] Ingredients
);
