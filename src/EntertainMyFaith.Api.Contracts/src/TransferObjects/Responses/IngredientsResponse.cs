using Api.Contracts.TransferObjects;

namespace Api.Contracts.Responses;

internal record struct IngredientsResponse(
    Ingredient[] Ingredients  
);

