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
    internal Recipe(RecipeId id, RecipeName name, RecipeDescription description, TimeSpan cookingTime, CreatorId creatorId)
        => (Id, Name, Description, CookingTime, CreatorId) = (id, name, description, cookingTime, creatorId);
    private Recipe() { }

    public RecipeId Id { get; init; }
    public CreatorId CreatorId { get; set; }
    public Author Author { get; set; } = null!;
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
        public static Recipe CreateNew(RecipeName name, RecipeDescription description, TimeSpan cookingTime, CreatorId creatorId)
            => new Recipe(new RecipeId(Guid.NewGuid().ToString()), name, description, cookingTime, creatorId);
        public static Recipe Restore(RecipeId id, RecipeName name, RecipeDescription description, TimeSpan cookingTime, CreatorId creatorId)
            => new Recipe(id, name, description, cookingTime, creatorId);
    }
}
