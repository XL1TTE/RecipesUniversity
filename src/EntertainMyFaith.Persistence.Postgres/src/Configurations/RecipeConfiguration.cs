using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configuration;

internal sealed class RecipeConfiguration : IEntityTypeConfiguration<Recipe>
{
    public void Configure(EntityTypeBuilder<Recipe> builder)
    {
        builder.HasKey(e => e.Id);
        builder.HasIndex(e => e.Id);

        builder.Property(e => e.Id).HasConversion(id => id.Value, id => new RecipeId(id));

        builder.HasMany(e => e.Ingredients).WithOne().HasForeignKey(e => e.RecipeId);
        builder.HasMany(e => e.Allergens).WithMany();

        builder.ComplexProperty(e => e.Name, builder =>
        {
            builder.Property(name => name.Value)
                .HasColumnName("Name");
        });

        builder.ComplexProperty(e => e.Description, builder =>
        {
            builder.Property(description => description.Value).HasColumnName("Description");
        });

    }
}
