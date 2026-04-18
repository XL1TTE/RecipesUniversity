
namespace Api.Contracts.TransferObjects;

/// <summary>
/// Ingredient details
/// </summary>
/// <param name="Id">Ingredient record id</param>
/// <param name="IngredientName">Ingredient name</param>
/// <param name="CreatorId">Author of the ingredient</param>
public record struct Ingredient(
    string Id,
    string IngredientName,
    string CreatorId
);


