namespace LibraryApi.Models;

public class Genre
{
    public int GenreId { get; set; }

    public string Name { get; set; } = "";

    public List<TrackGenre> TrackGenres { get; set; } = [];
}