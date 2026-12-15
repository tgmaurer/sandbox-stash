using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using Stash.Common.Entities;

namespace Stash.DataAccess.Schema;

public class SavedShelfConfiguration : IEntityTypeConfiguration<SavedShelf>
{
    public void Configure(EntityTypeBuilder<SavedShelf> builder)
    {
        builder.ToTable("SavedShelf");

        builder.Property(ss => ss.SavedAt).HasColumnName("SavedAt").IsRequired();

        builder.HasKey(ss => new { ss.UserId, ss.ShelfId });

        builder.HasOne(ss => ss.User)
            .WithMany(u => u.SavedShelves)
            .HasForeignKey(ss => ss.UserId)
            .OnDelete(DeleteBehavior.NoAction) // Not quite sure on that delete behavior yet.
            .IsRequired();

        builder.HasOne(ss => ss.Shelf)
            .WithMany(s => s.SavedBy)
            .HasForeignKey(ss => ss.ShelfId)
            .OnDelete(DeleteBehavior.NoAction) // Not quite sure on that delete behavior yet.
            .IsRequired();
    }
}
