
namespace Domain.Models;

public record struct AllergenId(string Value);
public record struct AllergenName(string Value)
{
    public string Value {get; init; } = !String.IsNullOrWhiteSpace(Value) 
        ? Value.Trim() 
        : throw new ArgumentException("Invalid allergen name");
}
public record Allergen
{
    internal Allergen(AllergenId id, AllergenName name) => (Id, Name) = (id, name);
    private Allergen() { }

    public AllergenId Id {get;}
    public AllergenName Name {get; set;}
}

public static class AllergenExtensions
{
    extension(Allergen ingredient)
    {
        public static Allergen CreateNew(AllergenName name)
            => new Allergen(new AllergenId(Guid.NewGuid().ToString()), name);
        public static Allergen Restore(AllergenId id, AllergenName name)
            => new Allergen(id, name);
    }
}
