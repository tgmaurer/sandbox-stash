namespace Stash.Common.Entities;

public class SavedShelf
{
    public int UserId { get; set; }
    public int ShelfId { get; set; }

    public DateTime SavedAt { get; set; }

    // Navigation properties
    /// <summary>The user who saved the shelf.</summary>
    public User? User { get; set; }

    /// <summary>The shelf that was saved.</summary>
    public Shelf? Shelf { get; set; }
}
