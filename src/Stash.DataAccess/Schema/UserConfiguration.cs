using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using Stash.Common.Entities;

namespace Stash.DataAccess.Schema;

internal class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");

        builder.HasKey(u => u.Id);
        builder.Property(u => u.Id).HasColumnName("Id").ValueGeneratedOnAdd();

        builder.Property(u => u.Username)
            .HasColumnName("Username")
            .HasMaxLength(30)
            .IsUnicode()
            .IsRequired();

        builder.Property(u => u.Email)
            .HasColumnName("Email")
            .HasMaxLength(254)
            .IsUnicode()
            .IsRequired();

        builder.Property(u => u.PasswordHash)
            .HasColumnName("PasswordHash")
            .IsUnicode()
            .IsRequired();

        builder.Property(u => u.DisplayName)
            .HasColumnName("DisplayName")
            .HasMaxLength(100)
            .IsUnicode();

        builder.Property(u => u.CreatedAt)
            .HasColumnName("CreatedAt")
            .IsRequired();

        builder.Property(u => u.UpdatedAt)
            .HasColumnName("UpdatedAt");

        // Redundant, configured on MediaItemsConfiguration.
        //builder.HasMany(u => u.Shelves)
        //    .WithOne(s => s.Owner)
        //    .HasForeignKey(s => s.OwnerId)
        //    .OnDelete(DeleteBehavior.Cascade);

        // Redundant, configured on MediaItemsConfiguration.
        //builder.HasMany(u => u.SavedShelves)
        //    .WithOne(ss => ss.User)
        //    .HasForeignKey(ss => ss.UserId)
        //    .OnDelete(DeleteBehavior.Cascade);

        // Redundant, configured on MediaItemsConfiguration.
        //builder.HasMany(u => u.MediaItems)
        //    .WithOne(mi => mi.Owner)
        //    .HasForeignKey(mi => mi.OwnerId)
        //    .OnDelete(DeleteBehavior.Cascade);
    }
}
