using System.Security.Claims;
using Api.Auth;

namespace Api.Middlewares;

internal class UserIdentityMiddleware(RequestDelegate next)
{
    public async Task Invoke(
        HttpContext context,
        IUserIdentityContext identityContext,
        ILogger<UserIdentityMiddleware> logger)
    {
        var identity = context.User.Identity;

        if (identity is { IsAuthenticated: true })
        {
            var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var nickname = context.User.FindFirst("preferred_username")?.Value ?? context.User.FindFirst(ClaimTypes.Name)?.Value;
            var email = context.User.FindFirst(ClaimTypes.Email)?.Value;

            logger.LogInformation($"[AUTH] User authenticated. User ID: {userId}, Nickname: {nickname}, Email: {email}");

            if (!string.IsNullOrEmpty(userId) && !string.IsNullOrEmpty(nickname) && !string.IsNullOrEmpty(email))
            {
                identityContext.SetUser(userId, nickname, email);
            }
        }

        await next(context);
    }
}
