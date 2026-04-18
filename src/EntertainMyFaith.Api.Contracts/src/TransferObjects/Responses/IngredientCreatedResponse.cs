
namespace Api.Contracts.Responses;

/// <summary>
/// Contains details of the created ingredient record
/// </summary>
/// <param name="IngredientId">Id attached to the created ingredient record</param>
/// <param name="IngredientName">Ingredient name</param>
/// <param name="CreatorId">Author of ingredient</param>
internal record struct IngredientCreatedResponse(
    string IngredientId,
    string IngredientName,
    string CreatorId
);

/// <summary>
/// Contains details of the updated ingredient record
/// </summary>
/// <param name="IngredientId">Id to the updated ingredient record</param>
/// <param name="IngredientName">Ingredient name</param>
/// <param name="CreatorId">User id who created the record</param>
internal record struct IngredientUpdatedResponse(
    string IngredientId,
    string IngredientName,
    string CreatorId
);

