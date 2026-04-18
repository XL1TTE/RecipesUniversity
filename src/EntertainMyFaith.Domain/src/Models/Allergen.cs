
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
    internal Allergen(AllergenId id, AllergenName name, CreatorId creatorId) => (Id, Name, CreatorId) = (id, name, creatorId);
    private Allergen() { }

    public AllergenId Id {get;}
    public AllergenName Name {get; set;}
    public CreatorId CreatorId {get; init;}
}

public static class AllergenExtensions
{
    extension(Allergen ingredient)
    {
        public static Allergen CreateNew(AllergenName name, CreatorId creatorId)
            => new Allergen(new AllergenId(Guid.NewGuid().ToString()), name, creatorId);
        public static Allergen Restore(AllergenId id, AllergenName name, CreatorId creatorId)
            => new Allergen(id, name, creatorId);
    }
}
