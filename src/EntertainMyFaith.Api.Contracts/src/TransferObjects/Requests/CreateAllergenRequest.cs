namespace Api.Contracts.Requests;


/// <summary>
/// Contains details of the allergen you willing to create
/// </summary>
/// <param name="Name">Name of the allergen</param>
public record CreateAllergenRequest(
    string Name
);
