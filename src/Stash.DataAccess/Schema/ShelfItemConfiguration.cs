using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using Stash.Common.Entities;

namespace Stash.DataAccess.Schema;

public class ShelfItemConfiguration : IEntityTypeConfiguration<ShelfItem>
{
    public void Configure(EntityTypeBuilder<ShelfItem> builder)
    {
        builder.ToTable("ShelfItem");

        builder.Property(si => si.Status).HasColumnName("Status").IsRequired();

        builder.Property(si => si.Note).HasColumnName("Note").HasMaxLength(2500).IsUnicode();

        builder.Property(si => si.AddedAt).HasColumnName("AddedAt").IsRequired();

        builder.HasKey(si => new { si.ShelfId, si.MediaItemId });

        builder.HasOne(si => si.Shelf)
            .WithMany(s => s.Items)
            .HasForeignKey(si => si.ShelfId)
            .OnDelete(DeleteBehavior.NoAction) // Not quite sure on that delete behavior yet.
            .IsRequired();

        builder.HasOne(si => si.MediaItem)
            .WithMany(mi => mi.ShelfItems)
            .HasForeignKey(si => si.MediaItemId)
            .OnDelete(DeleteBehavior.NoAction) // Not quite sure on that delete behavior yet.
            .IsRequired();
    }
}
