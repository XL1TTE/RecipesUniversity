using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configuration;

internal sealed class RecipeIngredientsConfiguration : IEntityTypeConfiguration<RecipeIngredient>
{
    public void Configure(EntityTypeBuilder<RecipeIngredient> builder)
    {
        builder.HasKey(e => e.Id);

        builder.HasOne(e => e.Ingredient).WithMany().HasForeignKey(e => e.IngredientId);
    }
}
