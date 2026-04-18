namespace Api.Contracts.Responses;

/// <summary>
/// Contains details of created allergen record
/// </summary>
/// <param name="AllergenId">Id attached to the created allergen record</param>
/// <param name="AllergenName">Allergen name</param>
/// <param name="CreatorId">Author of allergen</param>
public record AllergenCreatedResponse(
    string AllergenId,
    string AllergenName,
    string CreatorId
);

/// <summary>
/// Contains details of updated allergen record
/// </summary>
/// <param name="AllergenId">Id of the updated allergen record</param>
/// <param name="AllergenName">Allergen name</param>
/// <param name="CreatorId">User id who created the record</param>
internal record AllergenUpdatedResponse(
    string AllergenId,
    string AllergenName,
    string CreatorId
);
