using Microsoft.AspNetCore.Mvc;
using MovieDB.Api.Models;
using MovieDB.Api.Services;

namespace MovieDB.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class MoviesController : ControllerBase
{
    private readonly IMovieService _movieService;

    public MoviesController(IMovieService movieService)
    {
        _movieService = movieService;
    }

    /// <summary>Get all movies, optionally filtered by genre and/or release year.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<MovieResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<MovieResponse>>> GetAll(
        [FromQuery] string? genre = null,
        [FromQuery] int? releaseYear = null,
        CancellationToken cancellationToken = default)
    {
        var movies = await _movieService.GetAllAsync(genre, releaseYear, cancellationToken);
        return Ok(movies);
    }

    /// <summary>Get a movie by ID.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(MovieResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MovieResponse>> GetById(int id, CancellationToken cancellationToken = default)
    {
        var movie = await _movieService.GetByIdAsync(id, cancellationToken);
        if (movie is null) return NotFound();
        return Ok(movie);
    }

    /// <summary>Create a new movie.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(MovieResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<MovieResponse>> Create(
        [FromBody] CreateMovieRequest request,
        CancellationToken cancellationToken = default)
    {
        var movie = await _movieService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = movie.Id }, movie);
    }

    /// <summary>Update an existing movie.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(MovieResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<MovieResponse>> Update(
        int id,
        [FromBody] UpdateMovieRequest request,
        CancellationToken cancellationToken = default)
    {
        var movie = await _movieService.UpdateAsync(id, request, cancellationToken);
        if (movie is null) return NotFound();
        return Ok(movie);
    }

    /// <summary>Delete a movie.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken = default)
    {
        var deleted = await _movieService.DeleteAsync(id, cancellationToken);
        if (!deleted) return NotFound();
        return NoContent();
    }
}
