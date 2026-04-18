using Persistence.Maps;
using SparseFields.Core;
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

        services.AddSparseFields(options =>
        {
            options.WithMap(new RecipeMap());
            options.WithMap(new RecipeIngredientMap());
            options.WithMap(new IngredientMap());
            options.WithMap(new AllergenMap());
        });

        return services;
    }
}
