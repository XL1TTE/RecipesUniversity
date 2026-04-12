
namespace Api.Contracts.TransferObjects;

public enum Measurement : byte { Grams = 0, Milliliters = 1, Pieces = 2 }

/// <summary>
/// Details of the ingredient attached to the recipe 
/// </summary>
/// <param name="Quantity">Quantity of the attached ingredient</param>
/// <param name="Measurement">Measure to describe quantity of ingredient</param>
/// <param name="Ingredient">Attached ingredient</param>
public record struct RecipeIngredient(
    int Quantity,
    Measurement Measurement,
    Ingredient Ingredient
);
