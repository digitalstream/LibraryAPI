using Microsoft.EntityFrameworkCore;
using LibraryApi.Models;

namespace LibraryApi.Data;

public class LibraryDbContext : DbContext
{
    public LibraryDbContext(DbContextOptions<LibraryDbContext> options)
        : base(options)
    {
    }

    public DbSet<Track> Tracks { get; set; }

    public DbSet<Genre> Genres { get; set; }

    public DbSet<TrackGenre> TrackGenres { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // The TrackGenres table uses a composite key:
        // TrackId + GenreId together form the primary key
        modelBuilder.Entity<TrackGenre>()
            .HasKey(tg => new { tg.TrackId, tg.GenreId });

        // One Track can have many TrackGenre link rows
        modelBuilder.Entity<TrackGenre>()
            .HasOne(tg => tg.Track)
            .WithMany(t => t.TrackGenres)
            .HasForeignKey(tg => tg.TrackId);

        // One Genre can have many TrackGenre link rows
        modelBuilder.Entity<TrackGenre>()
            .HasOne(tg => tg.Genre)
            .WithMany(g => g.TrackGenres)
            .HasForeignKey(tg => tg.GenreId);
    }
}