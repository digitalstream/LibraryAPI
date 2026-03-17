// Access to the database context (our connection to SQL Server)
using LibraryApi.Data;

// ASP.NET attributes and controller base classes
using Microsoft.AspNetCore.Mvc;

// Entity Framework async database query helpers
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Controllers;

// Marks this class as an API controller (automatic model binding, validation, etc.)
[ApiController]

// Defines the route prefix for all endpoints in this controller
// This becomes: /genres
[Route("[controller]")]
public class GenresController : ControllerBase
{
    // Private reference to the database context
    // This allows the controller to query SQL Server
    private readonly LibraryDbContext _db;

    // Constructor runs when ASP.NET creates the controller
    // ASP.NET automatically injects the DbContext here
    public GenresController(LibraryDbContext db)
    {
        _db = db;
    }

    // HTTP GET endpoint
    // Route becomes: GET /genres
    [HttpGet]
    public async Task<IActionResult> GetGenres()
    {
        // Query the Genres table
        // Order the results alphabetically by name
        var genres = await _db.Genres
            .OrderBy(g => g.Name)
            .ToListAsync();

        // Return the results as JSON with HTTP 200 OK
        return Ok(genres);
    }
}