using Api.Contracts.Requests;

namespace Api.Contracts.Messages;

public record RecipeGenerationCompleted(
    string creatorId,
    string Json);

public record RecipeGenerationData
{
    public List<IngredientToCreate> IngredientsToCreate { get; init; } = [];
    public List<AllergenToCreate> AllergensToCreate { get; init; } = [];
    public CreateRecipeRequest RecipeCreateRequest { get; init; } = null!;
}

public record IngredientToCreate
{
    public string Name { get; init; } = string.Empty;
    public int Quantity { get; init; }
    public string Measurement { get; init; } = string.Empty;
}

public record AllergenToCreate
{
    public string Name { get; init; } = string.Empty;
}
