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
    internal Ingredient(IngredientId id, IngredientName name) => (Id, Name) = (id, name);
    private Ingredient() { }
    public IngredientId Id { get; init; }
    public IngredientName Name {get; set;}
}

public static class IngredientExtensions
{
    extension(Ingredient ingredient)
    {
        public static Ingredient CreateNew(IngredientName name) 
            => new Ingredient(new IngredientId(Guid.NewGuid().ToString()), name);
        public static Ingredient Restore(IngredientId id, IngredientName name) 
            => new Ingredient(id, name);
    }
}
