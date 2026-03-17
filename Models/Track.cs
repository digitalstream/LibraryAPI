namespace LibraryApi.Models;

public class Track
{
    public int TrackId { get; set; }

    public string FilePath { get; set; } = "";

    public string Artist { get; set; } = "";

    public string Title { get; set; } = "";

    public string Album { get; set; } = "";

    public int Year { get; set; }

    public int DurationSeconds { get; set; }

    public string SourceGroup { get; set; } = "";

    public string SourceSubGroup { get; set; } = "";

    // Links this track to its rows in the TrackGenres join table
    public List<TrackGenre> TrackGenres { get; set; } = [];

// Small thumbnail image stored in the database
public byte[]? ThumbnailImage { get; set; }

// MIME type for the thumbnail (e.g. image/jpeg)
public string? ThumbnailMimeType { get; set; }

}