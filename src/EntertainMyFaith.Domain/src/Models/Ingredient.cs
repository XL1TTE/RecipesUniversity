namespace Domain.Models;

public record struct IngredientId(string Value)
{
    public override string ToString() => Value;
}
public record struct IngredientName(string Value)
{
    public string Value { get; init; } = !String.IsNullOrWhiteSpace(Value)
        ? Value.Trim()
        : throw new ArgumentException("Invalid ingredient name");
}

public record Ingredient
{
    internal Ingredient(IngredientId id, IngredientName name, CreatorId creatorId) => (Id, Name, CreatorId) = (id, name, creatorId);
    private Ingredient() { }
    public IngredientId Id { get; init; }
    public IngredientName Name {get; set;}
    public CreatorId CreatorId {get; init;}
}

public static class IngredientExtensions
{
    extension(Ingredient ingredient)
    {
        public static Ingredient CreateNew(IngredientName name, CreatorId creatorId) 
            => new Ingredient(new IngredientId(Guid.NewGuid().ToString()), name, creatorId);
        public static Ingredient Restore(IngredientId id, IngredientName name, CreatorId creatorId) 
            => new Ingredient(id, name, creatorId);
    }
}
