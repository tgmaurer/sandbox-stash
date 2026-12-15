using Stash.Common.Enums;

namespace Stash.Common.Entities;

public class MediaItem
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public MediaType Type { get; set; }
    public string? Url { get; set; }
    public int? Year { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public int OwnerId { get; set; }


    // Navigation properties
    /// <summary>The user who owns the media item.</summary>
    public User? Owner { get; set; }

    /// <summary>The shelves that contain this media item.</summary>
    public ICollection<ShelfItem> ShelfItems { get; set; } = [];
}
