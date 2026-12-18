using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using Stash.Common.Entities;

namespace Stash.DataAccess.Schema;

internal class ShelfItemConfiguration : IEntityTypeConfiguration<ShelfItem>
{
    public void Configure(EntityTypeBuilder<ShelfItem> builder)
    {
        builder.ToTable("ShelfItems");

        builder.Property(si => si.Status).HasColumnName("Status").IsRequired();

        builder.Property(si => si.Note).HasColumnName("Note").HasMaxLength(2500).IsUnicode();

        builder.Property(si => si.AddedAt).HasColumnName("AddedAt").IsRequired();

        builder.HasKey(si => new { si.ShelfId, si.MediaItemId });

        builder.HasOne(si => si.Shelf)
            .WithMany(s => s.Items)
            .HasForeignKey(si => si.ShelfId)
            .OnDelete(DeleteBehavior.Cascade) // Deleting a shelf removes its entries; the media items themselves stay.
            .IsRequired();

        // SQL Server rejects a second cascade path to ShelfItem (User -> Shelf -> ShelfItem and
        // User -> MediaItem -> ShelfItem), so only EF cascades here: it deletes the ShelfItems it tracks,
        // the database itself has NO ACTION. Load or delete the ShelfItems before deleting a media item.
        builder.HasOne(si => si.MediaItem)
            .WithMany(mi => mi.ShelfItems)
            .HasForeignKey(si => si.MediaItemId)
            .OnDelete(DeleteBehavior.ClientCascade)
            .IsRequired();
    }
}
