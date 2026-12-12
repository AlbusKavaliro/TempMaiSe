using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AlbusKavaliro.TempMaiSe.Models;

namespace AlbusKavaliro.TempMaiSe.Samples.Api;

internal class PartialConfiguration : IEntityTypeConfiguration<PartialTemplate>
{
    public void Configure(EntityTypeBuilder<PartialTemplate> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.Property(p => p.Key).IsRequired();
        builder.HasIndex(p => p.Key).IsUnique();
        builder.OwnsMany(p => p.InlineAttachments);
    }
}
