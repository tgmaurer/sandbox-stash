using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using Stash.Common.Entities;

namespace Stash.DataAccess.Schema;

internal class ShelfConfiguration : IEntityTypeConfiguration<Shelf>
{
    public void Configure(EntityTypeBuilder<Shelf> builder)
    {
        builder.ToTable("Shelf");

        builder.HasKey(s => s.Id);
        builder.Property(s => s.Id).HasColumnName("Id").ValueGeneratedOnAdd();

        builder.Property(s => s.Name).HasColumnName("Name").HasMaxLength(254).IsUnicode().IsRequired();

        builder.Property(s => s.Description).HasColumnName("Description").HasMaxLength(5000).IsUnicode();

        builder.Property(s => s.IsPublic).HasColumnName("IsPublic").IsRequired();

        builder.Property(s => s.CreatedAt).HasColumnName("CreatedAt").IsRequired();

        builder.Property(s => s.UpdatedAt).HasColumnName("UpdatedAt");

        builder.HasOne(s => s.Owner)
            .WithMany(u => u.Shelves)
            .HasForeignKey(s => s.OwnerId)
            .OnDelete(DeleteBehavior.Cascade).IsRequired();
    }
}
