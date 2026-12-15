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

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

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

            // N:M Movie - Actor (tabellen MovieActor skapas automatiskt)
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