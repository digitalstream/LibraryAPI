namespace LibraryApi.Models;

public class TrackDto
{
    // Unique ID of the track in the database
    public int TrackId { get; set; }

    // Relative file path stored in the database
    public string FilePath { get; set; } = "";

    // Basic track metadata
    public string Artist { get; set; } = "";
    public string Title { get; set; } = "";
    public string Album { get; set; } = "";

    // Year and duration
    public int Year { get; set; }
    public int DurationSeconds { get; set; }

    // URL to fetch the small thumbnail image
public string ThumbnailUrl { get; set; } = "";

    // Library grouping from the folder structure
    public string SourceGroup { get; set; } = "";
    public string SourceSubGroup { get; set; } = "";

    // Simple list of genre names for the client/player
    public List<string> Genres { get; set; } = [];
}