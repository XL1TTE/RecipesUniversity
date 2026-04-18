using Api.Auth;
using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Persistence;

namespace Api.Middlewares;

internal class AuthorSyncMiddleware(RequestDelegate next)
{
    public async Task Invoke(
        HttpContext context,
        IUserIdentityContext identityContext,
        AppDbContext db,
        ILogger<AuthorSyncMiddleware> logger)
    {
        if (context.User.Identity is { IsAuthenticated: true })
        {
            try 
            {
                var creatorId = identityContext.UserId;
                var nickname = identityContext.Nickname;
                var email = identityContext.Email;

                var author = await db.Authors.FirstOrDefaultAsync(x => x.Id == creatorId);

                if (author == null)
                {
                    author = AuthorExtensions.Create(creatorId, nickname, email);
                    db.Authors.Add(author);
                    await db.SaveChangesAsync();
                    logger.LogInformation("Created new author record for {Nickname}", nickname);
                }
                else if (author.Nickname != nickname || author.Email != email)
                {
                    author.Nickname = nickname;
                    author.Email = email;
                    await db.SaveChangesAsync();
                    logger.LogInformation("Updated author record for {Nickname}", nickname);
                }
            }
            catch (UnauthorizedAccessException)
            {
                // Identity context not initialized, skip sync
            }
        }

        await next(context);
    }
}
