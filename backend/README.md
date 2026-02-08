# MovieDB API (.NET 10)

ASP.NET Core Web API for the MovieDB application. Uses SQLite by default and Entity Framework Core.

## Structure

- **Controllers/** – API endpoints (Movies, Health)
- **Models/** – Entity (`Movie`), DTOs (Create/Update request, Response)
- **Data/** – `MovieDbContext` and EF Core configuration
- **Services/** – `IMovieService` / `MovieService` for movie CRUD and filtering

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)

## Run

```bash
cd backend
dotnet run --project MovieDB.Api
```

API: `https://localhost:7xxx` (or the port shown in the console).  
Swagger UI: `https://localhost:7xxx/swagger` when running in Development.

## Endpoints

| Method | Path | Description |
|--------|------|-------------|
| GET | `/api/v1/movies` | List movies (optional `?genre=...&releaseYear=...`) |
| GET | `/api/v1/movies/{id}` | Get movie by ID |
| POST | `/api/v1/movies` | Create movie |
| PUT | `/api/v1/movies/{id}` | Update movie |
| DELETE | `/api/v1/movies/{id}` | Delete movie |
| GET | `/api/v1/health` | Health check |

## Configuration

- **Connection string**: `appsettings.json` → `ConnectionStrings:DefaultConnection` (default: `Data Source=moviedb.sqlite`).
- Override with environment variables or `appsettings.Development.json` as needed.
