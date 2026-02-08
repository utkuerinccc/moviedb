using Microsoft.EntityFrameworkCore;
using MovieDB.Api.Models;

namespace MovieDB.Api.Data;

public class MovieDbContext : DbContext
{
    public MovieDbContext(DbContextOptions<MovieDbContext> options)
        : base(options)
    {
    }

    public DbSet<Movie> Movies => Set<Movie>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Movie>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).IsRequired();
            entity.HasIndex(e => e.Title);
            entity.HasIndex(e => e.ReleaseYear);
            entity.HasIndex(e => e.Genre);
        });
    }
}
