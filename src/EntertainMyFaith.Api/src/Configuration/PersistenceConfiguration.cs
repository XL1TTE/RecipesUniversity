
using Microsoft.EntityFrameworkCore;
using Persistence.Injection;

namespace Api.Configuration;

internal static class PersistenceConfiguration
{
    extension(IHostApplicationBuilder builder)
    {
        internal IHostApplicationBuilder IncludePersistence(string connection)
        {
            builder.Services.IncludePersistenceServices(connection);
            return builder;
        }

    }
    extension(WebApplication app)
    {
        public async Task IncludeDatabaseAsync<TDbContext>(
            CancellationToken cancellationToken = default)
            where TDbContext : DbContext
        {
            using var scope = app.Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<TDbContext>();
            await context.Database.EnsureCreatedAsync(cancellationToken);
        }
    }
}

