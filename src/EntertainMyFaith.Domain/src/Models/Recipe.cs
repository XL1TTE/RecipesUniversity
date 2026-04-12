using System.Collections.ObjectModel;

namespace Domain.Models;


public record struct RecipeId(string Uuid)
{
    public override string ToString() => Uuid;
};

public record struct RecipeName(string Value)
{
    public string Value { get; init; } = !String.IsNullOrWhiteSpace(Value)
        ? Value.Trim()
        : throw new ArgumentException("Invalid allergen name");
}

public class Recipe
{
    internal Recipe(RecipeId id, RecipeName name) => (Id, Name) = (id, name);
    private Recipe() { }

    public RecipeId Id { get; init; }
    public RecipeName Name {get; set;}

    public Collection<RecipeIngredient> Ingredients {get; set;} = [];
    public Collection<Allergen> Allergens {get; set;} = [];
}

public static class RecipeExtensions
{
    extension(Recipe recipe)
    {
        public static Recipe CreateNew(RecipeName name)
            => new Recipe(new RecipeId(Guid.NewGuid().ToString()), name);
        public static Recipe Restore(RecipeId id, RecipeName name)
            => new Recipe(id, name);
    }
}
