namespace Domain.Models;

public record Author
{
    internal Author(CreatorId id, string nickname, string email) => (Id, Nickname, Email) = (id, nickname, email);
    private Author() { }

    public CreatorId Id { get; }
    public string Nickname { get; set; }
    public string Email { get; set; }
}

public static class AuthorExtensions
{
    public static Author Create(CreatorId id, string nickname, string email) => new Author(id, nickname, email);
}
