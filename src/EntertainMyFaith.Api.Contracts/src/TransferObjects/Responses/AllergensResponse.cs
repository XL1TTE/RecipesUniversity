using Api.Contracts.TransferObjects;

namespace Api.Contracts.Responses;

internal record struct AllergensResponse(
    Allergen[] Allergens
);
