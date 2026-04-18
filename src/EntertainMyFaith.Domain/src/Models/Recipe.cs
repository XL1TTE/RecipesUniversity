using System.Collections.ObjectModel;

namespace Domain.Models;


public record struct RecipeId(string Value)
{
    public override string ToString() => Value;
};

public record struct RecipeDescription(string Value)
{
    public string Value { get; init; } = !String.IsNullOrWhiteSpace(Value)
        ? Value.Trim()
        : throw new ArgumentException("Invalid allergen description");
}

public record struct RecipeName(string Value)
{
    public string Value { get; init; } = !String.IsNullOrWhiteSpace(Value)
        ? Value.Trim()
        : throw new ArgumentException("Invalid allergen name");
}

public class Recipe
{
    internal Recipe(RecipeId id, RecipeName name, RecipeDescription description, TimeSpan cookingTime)
        => (Id, Name, Description, CookingTime) = (id, name, description, cookingTime);
    private Recipe() { }

    public RecipeId Id { get; init; }
    public RecipeName Name {get; set;}
    public RecipeDescription Description { get; set; }
    public TimeSpan CookingTime { get; set; }
    public Collection<RecipeIngredient> Ingredients {get; set;} = [];
    public Collection<Allergen> Allergens {get; set;} = [];
}

public static class RecipeExtensions
{
    extension(Recipe recipe)
    {
        public static Recipe CreateNew(RecipeName name, RecipeDescription description, TimeSpan cookingTime)
            => new Recipe(new RecipeId(Guid.NewGuid().ToString()), name, description, cookingTime);
        public static Recipe Restore(RecipeId id, RecipeName name, RecipeDescription description, TimeSpan cookingTime)
            => new Recipe(id, name, description, cookingTime);
    }
}
