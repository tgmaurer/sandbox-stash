using Stash.Common.Enums;

namespace Stash.Common.Entities;

// Maybe make the Shelf to MediaItem relationship a one to many relationship, which would make this class unnecessary. (For simplicity of the project.
public class ShelfItem
{
    public int ShelfId { get; set; }
    public int MediaItemId { get; set; }

    public ItemStatus Status { get; set; }
    public string? Note { get; set; }
    public DateTime AddedAt { get; set; }

    // Navigation properties
    /// <summary>The shelf that contains the media item.</summary>
    public Shelf? Shelf { get; set; }

    /// <summary>The media item that is on the shelf.</summary>
    public MediaItem? MediaItem { get; set; }
}
