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

        // Hashes are short ASCII strings (BCrypt 60, ASP.NET Identity ~84, Argon2 ~100 chars);
        // 256 leaves room for any algorithm without falling back to nvarchar(max).
        builder.Property(u => u.PasswordHash)
            .HasColumnName("PasswordHash")
            .HasMaxLength(256)
            .IsUnicode(false)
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

        // Unique: no two accounts may share a username or an email. The default SQL Server
        // collation is case-insensitive, so "Foo@x.ch" and "foo@x.ch" count as the same.
        builder.HasIndex(u => u.Username).IsUnique();
        builder.HasIndex(u => u.Email).IsUnique();

        // Relationships are configured once, on the dependent side (the entity holding the foreign key):
        //   Shelves      -> ShelfConfiguration
        //   SavedShelves -> SavedShelfConfiguration
        //   MediaItems   -> MediaItemConfiguration
    }
}
