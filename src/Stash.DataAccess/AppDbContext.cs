using Microsoft.EntityFrameworkCore;
using Stash.Common.Entities;
using Stash.DataAccess.Schema;

namespace Stash.DataAccess;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Shelf> Shelves => Set<Shelf>();
    public DbSet<MediaItem> MediaItems => Set<MediaItem>();
    public DbSet<ShelfItem> ShelfItems => Set<ShelfItem>();
    public DbSet<SavedShelf> SavedShelves => Set<SavedShelf>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfiguration(new MediaItemConfiguration());
        modelBuilder.ApplyConfiguration(new ShelfConfiguration());
        modelBuilder.ApplyConfiguration(new ShelfItemConfiguration());
        modelBuilder.ApplyConfiguration(new SavedShelfConfiguration());
        modelBuilder.ApplyConfiguration(new UserConfiguration());
    }
}
