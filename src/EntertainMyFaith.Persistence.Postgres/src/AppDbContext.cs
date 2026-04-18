using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Persistence.Configuration;

namespace Persistence;

public sealed class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions options) : base(options){}
    
    public DbSet<Recipe> Recipes {get; init;}
    public DbSet<Ingredient> Ingredients {get; init;}
    public DbSet<Allergen> Allergens {get; init;}
    public DbSet<RecipeIngredient> RecipeIngredients {get; init;}
    public DbSet<Author> Authors {get; init;}

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.ApplyConfiguration(new RecipeConfiguration());
        builder.ApplyConfiguration(new IngredientConfiguration());
        builder.ApplyConfiguration(new AllergenConfiguration());
        builder.ApplyConfiguration(new RecipeIngredientsConfiguration());
        builder.ApplyConfiguration(new AuthorConfiguration());
    }
}
