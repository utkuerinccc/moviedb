using System.ComponentModel.DataAnnotations;

namespace MovieDB.Api.Models;

public class CreateMovieRequest
{
    [Required]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [StringLength(2000)]
    public string? Description { get; set; }

    [Range(1900, 2100)]
    public int? ReleaseYear { get; set; }

    [StringLength(100)]
    public string? Genre { get; set; }

    [Range(0, 10)]
    public decimal? Rating { get; set; }
}
