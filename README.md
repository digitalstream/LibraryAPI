# LibraryAPI

LibraryAPI is a self-hosted ASP.NET Core Web API for browsing, searching, and serving metadata from a personal music library.

It is designed around a filesystem-based media collection where MP3 files remain the source of truth, and SQL Server acts as a fast metadata index for client applications.

---

## Overview

This project demonstrates a practical, production-style backend architecture:

- Media files stored on disk
- Metadata indexed in SQL Server
- API delivers fast, structured responses using DTOs
- Artwork handled efficiently using small thumbnails and on-demand upgrades

The API is designed to support a custom media player, with fast browsing, flexible search, and efficient artwork loading.

---

## Features

- List all tracks
- Retrieve a single track by ID
- Filter by year
- Browse by folder structure (group and subgroup)
- Filter by genre
- Flexible search with multiple optional parameters
- Serve thumbnail artwork directly from the database
- Clean DTO-based API responses

---

## Tech Stack

- ASP.NET Core (.NET 8)
- Entity Framework Core
- SQL Server Express
- PowerShell (for library scanning and ingestion)
- IIS (target hosting environment)

---

## Library Structure

The media library is organised by folders:

- **Top-level folder → SourceGroup**
- **Second-level folder → SourceSubGroup**

Example:

```text
Music/
  Artists/
    David Gray/
  Rock/
    1990s/
  Playlists/
    Kiwi/

This structure is reflected directly in the API for browsing.

Database Design

Tables:

Tracks — core metadata and file location

Genres — lookup table

TrackGenres — many-to-many relationship

The database acts as a fast index of the filesystem.

MP3 files remain the source of truth for:

audio

embedded artwork

full metadata

API Endpoints
Tracks

GET /tracks

GET /tracks/{id}

GET /tracks/byyear/{year}

GET /tracks/bygroup/{group}

GET /tracks/bygroup/{group}/{subgroup}

GET /tracks/bygenre/{genre}

GET /tracks/search

Search Parameters

The search endpoint supports optional filters:

/tracks/search?artist=...&title=...&genre=...&year=...&group=...&subgroup=...

Filters can be combined for flexible queries.

Artwork

GET /tracks/{id}/thumbnail

Returns a small JPEG image stored in the database for fast UI loading.

Genres

GET /genres

Example Response
{
  "trackId": 212,
  "filePath": "Rock\\1990s\\Blink 182 - All The Small Things_normalized.mp3",
  "artist": "Blink-182",
  "title": "All The Small Things",
  "album": "Enema of the State",
  "year": 1999,
  "durationSeconds": 171,
  "sourceGroup": "Rock",
  "sourceSubGroup": "1990s",
  "thumbnailUrl": "/tracks/212/thumbnail",
  "genres": ["Rock"]
}
Artwork Strategy

The system uses a two-stage artwork approach:

Thumbnail (fast)

Stored in SQL Server

Returned via /tracks/{id}/thumbnail

Used for browsing and initial UI

Full artwork (high quality)

Embedded in MP3 files

Extracted by the player during playback

Replaces the thumbnail when available

This provides fast loading with progressive quality improvement.

Configuration

Create your own local configuration file:

appsettings.example.json → appsettings.json

Update the connection string:

"ConnectionStrings": {
  "MusicLibrary": "Server=YOUR_SERVER,PORT;Database=MusicLibrary;User Id=YOUR_USER;Password=YOUR_PASSWORD;TrustServerCertificate=True"
}
Running Locally
dotnet restore
dotnet build
dotnet run
Notes

This repository does not include:

personal media files

private library data

real database credentials

deployment-specific configuration

It is intended as a clean, portable example of the API design and architecture.

Future Improvements

Streaming endpoint for media playback

Playlist and album APIs

Caching strategies for artwork

Authentication for multi-user access

Docker support

Author

Built as part of a self-hosted media platform and portfolio project.
```
