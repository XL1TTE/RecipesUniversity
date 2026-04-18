namespace Domain.Models;

public enum Measurement : byte { Grams = 0, Milliliters = 1, Pieces = 2 }

public record RecipeIngredient(
    string Id,    
    RecipeId RecipeId,
    IngredientId IngredientId,
    int Quantity,
    Measurement Measurement
)
{
    public Ingredient Ingredient { get; init; } = null!;
}

public static class RecipeIngredientExtensions
{
    extension(RecipeIngredient item)
    {
        public static RecipeIngredient CreateNew(RecipeId recipe, IngredientId ingredient, int quantity, Measurement measurement)
            => new RecipeIngredient(Id: Guid.NewGuid().ToString(), RecipeId: recipe, IngredientId: ingredient, Quantity: quantity, Measurement: measurement);
    }
}
