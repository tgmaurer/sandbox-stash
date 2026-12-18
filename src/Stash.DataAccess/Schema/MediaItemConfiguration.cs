using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using Stash.Common.Entities;

namespace Stash.DataAccess.Schema;

internal class MediaItemConfiguration : IEntityTypeConfiguration<MediaItem>
{
    public void Configure(EntityTypeBuilder<MediaItem> builder)
    {
        builder.ToTable("MediaItems");

        builder.HasKey(mi => mi.Id);
        builder.Property(mi => mi.Id).HasColumnName("Id").ValueGeneratedOnAdd();

        builder.Property(mi => mi.Title).HasColumnName("Title").HasMaxLength(500).IsUnicode().IsRequired();

        builder.Property(mi => mi.Type).HasColumnName("Type").IsRequired();

        builder.Property(mi => mi.Url).HasColumnName("Url").HasMaxLength(3000).IsUnicode();

        builder.Property(mi => mi.Year).HasColumnName("Year");

        builder.Property(mi => mi.CreatedAt).HasColumnName("CreatedAt").IsRequired();

        builder.Property(mi => mi.UpdatedAt).HasColumnName("UpdatedAt");

        builder.HasOne(mi => mi.Owner).WithMany(u => u.MediaItems).HasForeignKey(mi => mi.OwnerId).OnDelete(DeleteBehavior.Cascade).IsRequired();

        // Configured on the dependent side (the entity holding the foreign key):
        //   ShelfItems -> ShelfItemConfiguration
    }
}
