using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configuration;

internal sealed class AllergenConfiguration : IEntityTypeConfiguration<Allergen>
{
    public void Configure(EntityTypeBuilder<Allergen> builder)
    {
        builder.HasKey(e => e.Id);
        builder.HasIndex(e => e.Id);

        builder.Property(e => e.Id).HasConversion(id => id.Value, id => new AllergenId(id));

        builder.Property(e => e.CreatorId).HasConversion(id => id.Value, value => new CreatorId(value));

        builder.ComplexProperty(e => e.Name, builder =>
        {
            builder.Property(name => name.Value)
                .HasColumnName("Name");
        });

    }
}
