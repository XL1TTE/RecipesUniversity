
namespace Api.Contracts.TransferObjects;

internal enum Measurement : byte { Grams = 0, Milliliters = 1, Pieces = 2 }

internal record struct RecipeIngredient(
    int Quantity,
    Measurement Measurement,
    Ingredient Ingredient
);
