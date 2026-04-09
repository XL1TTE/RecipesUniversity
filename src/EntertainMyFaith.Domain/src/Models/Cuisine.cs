namespace Domain.Models;

public record struct CuisineId(Guid uuid);

public record struct CuisineTitle(string Title)
{
    public string Title {
        get; 
        init { field = !String.IsNullOrWhiteSpace(value) && value.Length >= 6 && value.Length <= 32
            ? value.Trim()
            : throw new ArgumentException("Invalid cuisine title!");
        } 
    } = Title;

}
public record Cuisine
{
    internal Cuisine(CuisineId id, CuisineTitle title) => (Id, Title) = (id, title);
    public CuisineId Id {get;}
    public CuisineTitle Title {get; set;}
}
