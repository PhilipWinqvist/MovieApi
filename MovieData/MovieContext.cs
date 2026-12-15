using Microsoft.EntityFrameworkCore;
using MovieCore.Models;

namespace MovieData
{
    public class MovieContext(DbContextOptions<MovieContext> options) : DbContext(options)
    {
        public DbSet<Movie> Movie { get; set; } = default!;
        public DbSet<MovieDetails> MovieDetails { get; set; } = default!;
        public DbSet<Review> Review { get; set; } = default!;
        public DbSet<Actor> Actor { get; set; } = default!;
        public DbSet<Genre> Genre { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // N:1 Movie - Genre
            modelBuilder.Entity<Movie>()
                .HasOne(m => m.Genre)
                .WithMany(g => g.Movies)
                .HasForeignKey(m => m.GenreId);

            modelBuilder.Entity<Genre>()
                .Property(g => g.Name)
                .HasMaxLength(100);

            modelBuilder.Entity<Genre>()
                .HasIndex(g => g.Name)
                .IsUnique();

            // 1:1 Movie - MovieDetails
            modelBuilder.Entity<Movie>()
                .HasOne(m => m.Details)
                .WithOne(d => d.Movie)
                .HasForeignKey<MovieDetails>(d => d.MovieId);

            // 1:M Movie - Review
            modelBuilder.Entity<Movie>()
                .HasMany(m => m.Reviews)
                .WithOne(r => r.Movie)
                .HasForeignKey(r => r.MovieId);

            // N:M Movie - Actor
            modelBuilder.Entity<Movie>()
                .HasMany(m => m.Actors)
                .WithMany(a => a.Movies)
                .UsingEntity(j => j.ToTable("MovieActor"));

            modelBuilder.Entity<MovieDetails>()
                .Property(d => d.Budget)
                .HasPrecision(18, 2);
        }
    }
}