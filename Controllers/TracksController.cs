using LibraryApi.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibraryApi.Models;

namespace LibraryApi.Controllers;

[ApiController]
[Route("[controller]")]
public class TracksController : ControllerBase
{
    private readonly LibraryDbContext _db;

    public TracksController(LibraryDbContext db)
    {
        _db = db;
    }

    // HTTP GET endpoint
    // Route becomes: GET /tracks
    [HttpGet]
    public async Task<IActionResult> GetTracks()
    {
        var tracks = await _db.Tracks
            .Include(t => t.TrackGenres)
                .ThenInclude(tg => tg.Genre)
            .OrderBy(t => t.Artist)
            .ThenBy(t => t.Title)
            .Select(t => new TrackDto
            {
                TrackId = t.TrackId,
                FilePath = t.FilePath,
                Artist = t.Artist,
                Title = t.Title,
                Album = t.Album,
                Year = t.Year,
ThumbnailUrl = $"/tracks/{t.TrackId}/thumbnail",
                DurationSeconds = t.DurationSeconds,
                SourceGroup = t.SourceGroup,
                SourceSubGroup = t.SourceSubGroup,
                Genres = t.TrackGenres
                    .Select(tg => tg.Genre.Name)
                    .OrderBy(name => name)
                    .ToList()
            })
            .ToListAsync();

        return Ok(tracks);
    }

    // HTTP GET endpoint
    // Route becomes: GET /tracks/{id}
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetTrack(int id)
    {
        // Query one track by ID and include its related genres
        var track = await _db.Tracks
            .Include(t => t.TrackGenres)
                .ThenInclude(tg => tg.Genre)
            .Where(t => t.TrackId == id)
            .Select(t => new TrackDto
            {
                TrackId = t.TrackId,
                FilePath = t.FilePath,
                Artist = t.Artist,
                Title = t.Title,
                Album = t.Album,
                Year = t.Year,
ThumbnailUrl = $"/tracks/{t.TrackId}/thumbnail",
                DurationSeconds = t.DurationSeconds,
                SourceGroup = t.SourceGroup,
                SourceSubGroup = t.SourceSubGroup,
                Genres = t.TrackGenres
                    .Select(tg => tg.Genre.Name)
                    .OrderBy(name => name)
                    .ToList()
            })
            .FirstOrDefaultAsync();

        // If no track exists for this ID, return 404
        if (track == null)
            return NotFound();

        // Return the track as JSON
        return Ok(track);
    }

    // HTTP GET endpoint
    // Route becomes: GET /tracks/byyear/{year}
    [HttpGet("byyear/{year:int}")]
    public async Task<IActionResult> GetTracksByYear(int year)
    {
        // Query tracks for the given year and include related genres
        var tracks = await _db.Tracks
            .Include(t => t.TrackGenres)
                .ThenInclude(tg => tg.Genre)
            .Where(t => t.Year == year)
            .OrderBy(t => t.Artist)
            .ThenBy(t => t.Title)
            .Select(t => new TrackDto
            {
                TrackId = t.TrackId,
                FilePath = t.FilePath,
                Artist = t.Artist,
                Title = t.Title,
                Album = t.Album,
                Year = t.Year,
ThumbnailUrl = $"/tracks/{t.TrackId}/thumbnail",
                DurationSeconds = t.DurationSeconds,
                SourceGroup = t.SourceGroup,
                SourceSubGroup = t.SourceSubGroup,
                Genres = t.TrackGenres
                    .Select(tg => tg.Genre.Name)
                    .OrderBy(name => name)
                    .ToList()
            })
            .ToListAsync();

        // Return the matching tracks as JSON
        return Ok(tracks);
    }

    // HTTP GET endpoint
    // Route becomes: GET /tracks/bygroup/{group}
    [HttpGet("bygroup/{group}")]
    public async Task<IActionResult> GetTracksByGroup(string group)
    {
        // Query tracks for the given source group and include related genres
        var tracks = await _db.Tracks
            .Include(t => t.TrackGenres)
                .ThenInclude(tg => tg.Genre)
            .Where(t => t.SourceGroup == group)
            .OrderBy(t => t.Artist)
            .ThenBy(t => t.Title)
            .Select(t => new TrackDto
            {
                TrackId = t.TrackId,
                FilePath = t.FilePath,
                Artist = t.Artist,
                Title = t.Title,
                Album = t.Album,
                Year = t.Year,
ThumbnailUrl = $"/tracks/{t.TrackId}/thumbnail",
                DurationSeconds = t.DurationSeconds,
                SourceGroup = t.SourceGroup,
                SourceSubGroup = t.SourceSubGroup,
                Genres = t.TrackGenres
                    .Select(tg => tg.Genre.Name)
                    .OrderBy(name => name)
                    .ToList()
            })
            .ToListAsync();

        // Return the matching tracks as JSON
        return Ok(tracks);
    }


    // HTTP GET endpoint
    // Route becomes: GET /tracks/bygroup/{group}/{subgroup}
    [HttpGet("bygroup/{group}/{subgroup}")]
    public async Task<IActionResult> GetTracksByGroupAndSubGroup(string group, string subgroup)
    {
        // Query tracks for the given group and subgroup and include related genres
        var tracks = await _db.Tracks
            .Include(t => t.TrackGenres)
                .ThenInclude(tg => tg.Genre)
            .Where(t => t.SourceGroup == group && t.SourceSubGroup == subgroup)
            .OrderBy(t => t.Artist)
            .ThenBy(t => t.Title)
            .Select(t => new TrackDto
            {
                TrackId = t.TrackId,
                FilePath = t.FilePath,
                Artist = t.Artist,
                Title = t.Title,
                Album = t.Album,
                Year = t.Year,
ThumbnailUrl = $"/tracks/{t.TrackId}/thumbnail",
                DurationSeconds = t.DurationSeconds,
                SourceGroup = t.SourceGroup,
                SourceSubGroup = t.SourceSubGroup,
                Genres = t.TrackGenres
                    .Select(tg => tg.Genre.Name)
                    .OrderBy(name => name)
                    .ToList()
            })
            .ToListAsync();

        // Return the matching tracks as JSON
        return Ok(tracks);
    }

// HTTP GET endpoint
// Route becomes:
// GET /tracks/search?artist=...&title=...&genre=...&year=...&group=...&subgroup=...
[HttpGet("search")]
public async Task<IActionResult> SearchTracks(
    [FromQuery] string? artist,
    [FromQuery] string? title,
    [FromQuery] string? genre,
    [FromQuery] int? year,
    [FromQuery] string? group,
    [FromQuery] string? subgroup)
{
    // Start with Tracks and include related genres
    var query = _db.Tracks
        .Include(t => t.TrackGenres)
            .ThenInclude(tg => tg.Genre)
        .AsQueryable();

    // Filter by artist if provided
    if (!string.IsNullOrWhiteSpace(artist))
    {
        query = query.Where(t => t.Artist.Contains(artist));
    }

    // Filter by title if provided
    if (!string.IsNullOrWhiteSpace(title))
    {
        query = query.Where(t => t.Title.Contains(title));
    }

    // Filter by genre if provided
    if (!string.IsNullOrWhiteSpace(genre))
    {
        query = query.Where(t => t.TrackGenres.Any(tg => tg.Genre.Name == genre));
    }

    // Filter by year if provided
    if (year.HasValue)
    {
        query = query.Where(t => t.Year == year.Value);
    }

    // Filter by top-level folder group if provided
    if (!string.IsNullOrWhiteSpace(group))
    {
        query = query.Where(t => t.SourceGroup == group);
    }

    // Filter by second-level folder subgroup if provided
    if (!string.IsNullOrWhiteSpace(subgroup))
    {
        query = query.Where(t => t.SourceSubGroup == subgroup);
    }

    // Shape the results into TrackDto objects
    var tracks = await query
        .OrderBy(t => t.Artist)
        .ThenBy(t => t.Title)
        .Select(t => new TrackDto
        {
            TrackId = t.TrackId,
            FilePath = t.FilePath,
            Artist = t.Artist,
            Title = t.Title,
            Album = t.Album,
            Year = t.Year,
            DurationSeconds = t.DurationSeconds,
            SourceGroup = t.SourceGroup,
            SourceSubGroup = t.SourceSubGroup,
            ThumbnailUrl = $"/tracks/{t.TrackId}/thumbnail",
            Genres = t.TrackGenres
                .Select(tg => tg.Genre.Name)
                .OrderBy(name => name)
                .ToList()
        })
        .ToListAsync();

    // Return the matching tracks as JSON
    return Ok(tracks);
}

    // HTTP GET endpoint
    // Route becomes: GET /tracks/bygenre/{genre}
    [HttpGet("bygenre/{genre}")]
    public async Task<IActionResult> GetTracksByGenre(string genre)
    {
        // Query tracks that have at least one matching genre
        var tracks = await _db.Tracks
            .Include(t => t.TrackGenres)
                .ThenInclude(tg => tg.Genre)
            .Where(t => t.TrackGenres.Any(tg => tg.Genre.Name == genre))
            .OrderBy(t => t.Artist)
            .ThenBy(t => t.Title)
            .Select(t => new TrackDto
            {
                TrackId = t.TrackId,
                FilePath = t.FilePath,
                Artist = t.Artist,
                Title = t.Title,
                Album = t.Album,
                Year = t.Year,
ThumbnailUrl = $"/tracks/{t.TrackId}/thumbnail",
                DurationSeconds = t.DurationSeconds,
                SourceGroup = t.SourceGroup,
                SourceSubGroup = t.SourceSubGroup,
                Genres = t.TrackGenres
                    .Select(tg => tg.Genre.Name)
                    .OrderBy(name => name)
                    .ToList()
            })
            .ToListAsync();

        return Ok(tracks);
    }

// HTTP GET endpoint
// Route becomes: GET /tracks/{id}/thumbnail
[HttpGet("{id:int}/thumbnail")]
public async Task<IActionResult> GetThumbnail(int id)
{
    // Get just the thumbnail fields from the database
    var result = await _db.Tracks
        .Where(t => t.TrackId == id)
        .Select(t => new
        {
            t.ThumbnailImage,
            t.ThumbnailMimeType
        })
        .FirstOrDefaultAsync();

    // If no track found, return 404
    if (result == null || result.ThumbnailImage == null)
        return NotFound();

    // Return the image bytes with the correct MIME type
    return File(result.ThumbnailImage, result.ThumbnailMimeType ?? "image/jpeg");
}

}