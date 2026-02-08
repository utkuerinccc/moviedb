using MovieDB.Api.Models;

namespace MovieDB.Api.Services;

public interface IMovieService
{
    Task<IEnumerable<MovieResponse>> GetAllAsync(string? genre = null, int? releaseYear = null, CancellationToken cancellationToken = default);
    Task<MovieResponse?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<MovieResponse> CreateAsync(CreateMovieRequest request, CancellationToken cancellationToken = default);
    Task<MovieResponse?> UpdateAsync(int id, UpdateMovieRequest request, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
