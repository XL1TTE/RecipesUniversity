
namespace Api.Contracts.Responses;

internal record struct IngredientCreatedResponse(
    string IngredientId,
    string IngredientName
);

internal record struct IngredientUpdatedResponse(
    string IngredientId,
    string IngredientName
);

