
namespace Api.Contracts.Responses;

/// <summary>
/// Contains details of the created ingredient record
/// </summary>
/// <param name="IngredientId">Id attached to the created ingredient record</param>
/// <param name="IngredientName">Ingredient name</param>
internal record struct IngredientCreatedResponse(
    string IngredientId,
    string IngredientName
);

/// <summary>
/// Contains details of the updated ingredient record
/// </summary>
/// <param name="IngredientId">Id to the updated ingredient record</param>
/// <param name="IngredientName">Ingredient name</param>
internal record struct IngredientUpdatedResponse(
    string IngredientId,
    string IngredientName
);

