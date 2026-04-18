namespace Api.Contracts.TransferObjects;

internal record struct RecipeLight(string Id, string CreatorId, string RecipeName);

internal record struct RecipeExtended(
    string Id,
    string CreatorId,
    string RecipeName,
    string RecipeDescription,
    TimeSpan CookingTime,

    Author Author,
    Allergen[] Allergens,
    RecipeIngredient[] Ingredients
);

internal enum RecipeSorting : byte { id = 0, id_desc = 1, name = 2, name_desc = 3 }
