namespace Stash.Common.Entities;

public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string? DisplayName { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    // Navigation properties
    public ICollection<Shelf> Shelves { get; set; } = [];
    public ICollection<SavedShelf> SavedShelves { get; set; } = [];
    public ICollection<MediaItem> MediaItems { get; set; } = [];
}
