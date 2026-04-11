namespace Api.Contracts.Responses;

internal record AllergenCreatedResponse(
    string AllergenId,
    string AllergenName
);
internal record AllergenUpdatedResponse(
    string AllergenId,
    string AllergenName
);
