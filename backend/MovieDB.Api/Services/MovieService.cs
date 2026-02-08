using Microsoft.EntityFrameworkCore;
using MovieDB.Api.Data;
using MovieDB.Api.Models;

namespace MovieDB.Api.Services;

public class MovieService : IMovieService
{
    private readonly MovieDbContext _db;

    public MovieService(MovieDbContext db)
    {
        _db = db;
    }

    public async Task<IEnumerable<MovieResponse>> GetAllAsync(string? genre = null, int? releaseYear = null, CancellationToken cancellationToken = default)
    {
        var query = _db.Movies.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(genre))
            query = query.Where(m => m.Genre != null && m.Genre.Contains(genre));
        if (releaseYear.HasValue)
            query = query.Where(m => m.ReleaseYear == releaseYear.Value);

        var list = await query.OrderBy(m => m.Title).ToListAsync(cancellationToken);
        return list.Select(MapToResponse);
    }

    public async Task<MovieResponse?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var movie = await _db.Movies.AsNoTracking().FirstOrDefaultAsync(m => m.Id == id, cancellationToken);
        return movie is null ? null : MapToResponse(movie);
    }

    public async Task<MovieResponse> CreateAsync(CreateMovieRequest request, CancellationToken cancellationToken = default)
    {
        var movie = new Movie
        {
            Title = request.Title,
            Description = request.Description,
            ReleaseYear = request.ReleaseYear,
            Genre = request.Genre,
            Rating = request.Rating
        };
        _db.Movies.Add(movie);
        await _db.SaveChangesAsync(cancellationToken);
        return MapToResponse(movie);
    }

    public async Task<MovieResponse?> UpdateAsync(int id, UpdateMovieRequest request, CancellationToken cancellationToken = default)
    {
        var movie = await _db.Movies.FindAsync(new object[] { id }, cancellationToken);
        if (movie is null) return null;

        if (request.Title is not null) movie.Title = request.Title;
        if (request.Description is not null) movie.Description = request.Description;
        if (request.ReleaseYear is not null) movie.ReleaseYear = request.ReleaseYear;
        if (request.Genre is not null) movie.Genre = request.Genre;
        if (request.Rating is not null) movie.Rating = request.Rating;
        movie.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync(cancellationToken);
        return MapToResponse(movie);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var movie = await _db.Movies.FindAsync(new object[] { id }, cancellationToken);
        if (movie is null) return false;
        _db.Movies.Remove(movie);
        await _db.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static MovieResponse MapToResponse(Movie m) => new()
    {
        Id = m.Id,
        Title = m.Title,
        Description = m.Description,
        ReleaseYear = m.ReleaseYear,
        Genre = m.Genre,
        Rating = m.Rating,
        CreatedAt = m.CreatedAt,
        UpdatedAt = m.UpdatedAt
    };
}
