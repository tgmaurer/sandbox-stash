using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using Stash.Common.Entities;

namespace Stash.DataAccess.Schema;

internal class ShelfConfiguration : IEntityTypeConfiguration<Shelf>
{
    public void Configure(EntityTypeBuilder<Shelf> builder)
    {
        builder.ToTable("Shelves");

        builder.HasKey(s => s.Id);
        builder.Property(s => s.Id).HasColumnName("Id").ValueGeneratedOnAdd();

        builder.Property(s => s.Name).HasColumnName("Name").HasMaxLength(100).IsUnicode().IsRequired();

        // nvarchar(n) goes up to 4000; anything above silently becomes nvarchar(max) and is no longer enforced.
        builder.Property(s => s.Description).HasColumnName("Description").HasMaxLength(2000).IsUnicode();

        builder.Property(s => s.IsPublic).HasColumnName("IsPublic").IsRequired();

        builder.Property(s => s.CreatedAt).HasColumnName("CreatedAt").IsRequired();

        builder.Property(s => s.UpdatedAt).HasColumnName("UpdatedAt");

        builder.HasOne(s => s.Owner)
            .WithMany(u => u.Shelves)
            .HasForeignKey(s => s.OwnerId)
            .OnDelete(DeleteBehavior.Cascade).IsRequired();

        // Configured on the dependent side (the entity holding the foreign key):
        //   Items   -> ShelfItemConfiguration
        //   SavedBy -> SavedShelfConfiguration
    }
}
