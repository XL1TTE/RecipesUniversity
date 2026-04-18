using Domain.Models;

namespace Api.Auth;

internal interface IUserIdentityContext
{
    CreatorId UserId { get; }
    string Nickname { get; }
    string Email { get; }
    void SetUser(string userId, string nickname, string email);
}

internal class UserIdentityContext : IUserIdentityContext
{
    private CreatorId? _userId;
    private string? _nickname;
    private string? _email;

    public CreatorId UserId => _userId ?? throw new UnauthorizedAccessException("User identity is not initialized.");
    public string Nickname => _nickname ?? throw new UnauthorizedAccessException("User identity is not initialized.");
    public string Email => _email ?? throw new UnauthorizedAccessException("User identity is not initialized.");

    public void SetUser(string userId, string nickname, string email)
    {
        _userId = new CreatorId(userId);
        _nickname = nickname;
        _email = email;
    }
}
