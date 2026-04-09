
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Persistence.Injection;

public static class WebHostBuilderExtensions
{
    public static IServiceCollection IncludePersistenceServices(this IServiceCollection services, string connection)
    {
        services.AddDbContext<AppDbContext>(options =>
        {
            options.UseNpgsql(connection);
        });
        
        return services;
    }
}
