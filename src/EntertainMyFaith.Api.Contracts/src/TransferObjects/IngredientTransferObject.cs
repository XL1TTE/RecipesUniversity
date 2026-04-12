
namespace Api.Contracts.TransferObjects;

/// <summary>
/// Ingredient details
/// </summary>
/// <param name="Id">Ingredient record id</param>
/// <param name="IngredientName">Ingredient name</param>
public record struct Ingredient(
    string Id,
    string IngredientName
);


