using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configuration;

internal sealed class RecipeConfiguration : IEntityTypeConfiguration<Recipe>
{
    public void Configure(EntityTypeBuilder<Recipe> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).HasConversion(id => id.Uuid, id => new RecipeId(id));


        builder.HasMany(e => e.Ingredients).WithOne().HasForeignKey(e => e.RecipeId);
        builder.HasMany(e => e.Allergens).WithMany();
        
        builder.Property(e => e.Name)
        .HasConversion(name => name.Value, name => new RecipeName(name));
    }
}
