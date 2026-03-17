namespace LibraryApi.Models;

public class TrackGenre
{
    public int TrackId { get; set; }

    public int GenreId { get; set; }

        // Navigation to the Track this link belongs to
    public Track Track { get; set; } = null!;

    // Navigation to the Genre this link belongs to
    public Genre Genre { get; set; } = null!;
}