
namespace Api.Contracts.TransferObjects;

/// <summary>
/// Allergen details
/// </summary>
/// <param name="Id">Allergen record id</param>
/// <param name="AllergenName">Allergen name</param>
public record struct Allergen(
    string Id,
    string AllergenName
);
