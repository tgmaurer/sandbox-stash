namespace Stash.Common.Entities;

public class Shelf
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsPublic { get; set; }
    public int OwnerId { get; set; }
    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    // Navigation properties
    /// <summary>The user who owns the shelf.</summary>
    public User? Owner { get; set; }

    /// <summary>The items stored on the shelf.</summary>
    public ICollection<ShelfItem> Items { get; set; } = [];

    ///<summary>Who saved the shelf.</summary>
    public ICollection<SavedShelf> SavedBy { get; set; } = [];
}