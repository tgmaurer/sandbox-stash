using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using Stash.Common.Entities;

namespace Stash.DataAccess.Schema;

internal class SavedShelfConfiguration : IEntityTypeConfiguration<SavedShelf>
{
    public void Configure(EntityTypeBuilder<SavedShelf> builder)
    {
        builder.ToTable("SavedShelves");

        builder.Property(ss => ss.SavedAt).HasColumnName("SavedAt").IsRequired();

        builder.HasKey(ss => new { ss.UserId, ss.ShelfId });

        // SQL Server rejects a second cascade path to SavedShelf (User -> SavedShelf and
        // User -> Shelf -> SavedShelf), so only EF cascades here: it deletes the SavedShelves it tracks,
        // the database itself has NO ACTION. Load or delete them before deleting a user.
        builder.HasOne(ss => ss.User)
            .WithMany(u => u.SavedShelves)
            .HasForeignKey(ss => ss.UserId)
            .OnDelete(DeleteBehavior.ClientCascade)
            .IsRequired();

        builder.HasOne(ss => ss.Shelf)
            .WithMany(s => s.SavedBy)
            .HasForeignKey(ss => ss.ShelfId)
            .OnDelete(DeleteBehavior.Cascade) // Deleting a shelf removes it from everyone's saved list.
            .IsRequired();
    }
}
