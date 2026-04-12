
namespace Api.Contracts.Requests;

/// <summary>
/// Contains details of the ingredient you willing to create
/// </summary>
/// <param name="Name">Ingredient name</param>
public record CreateIngredientRequest(
    string Name
);
