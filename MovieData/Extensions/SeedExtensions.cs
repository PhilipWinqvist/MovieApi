using Microsoft.Extensions.DependencyInjection;
using MovieCore.Models;

namespace MovieData.Extensions
{
    public static class SeedExtensions
    {
        public static void SeedData(this IServiceProvider services)
        {
            using var scope = services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<MovieContext>();

            // Seeda bara om databasen är tom
            if (context.Movie.Any())
            {
                return;
            }

            var drama = new Genre { Name = "Drama" };
            var sciFi = new Genre { Name = "Sci-Fi" };
            var comedy = new Genre { Name = "Comedy" };
            var documentary = new Genre { Name = "Documentary" };
            var animation = new Genre { Name = "Animation" };
            var action = new Genre { Name = "Action" };

            context.Genre.AddRange(drama, sciFi, comedy, documentary, animation, action);

            var tomHanks = new Actor { Name = "Tom Hanks", BirthYear = 1956 };
            var leo = new Actor { Name = "Leonardo DiCaprio", BirthYear = 1974 };
            var margot = new Actor { Name = "Margot Robbie", BirthYear = 1990 };
            var morgan = new Actor { Name = "Morgan Freeman", BirthYear = 1937 };
            var tim = new Actor { Name = "Tim Robbins", BirthYear = 1958 };

            var movies = new List<Movie>
            {
                new Movie
                {
                    Title = "Forrest Gump",
                    Year = 1994,
                    Genre = drama,
                    Duration = 142,
                    Details = new MovieDetails
                    {
                        Synopsis = "En man med gott hjärta råkar vara med om flera av USA:s historiska händelser.",
                        Language = "English",
                        Budget = 55000000m
                    },
                    Reviews = new List<Review>
                    {
                        new Review { ReviewerName = "Anna", Comment = "Rörande och roligt.", Rating = 5 },
                        new Review { ReviewerName = "Erik", Comment = "En klassiker.", Rating = 4 }
                    },
                    Actors = new List<Actor> { tomHanks }
                },
                new Movie
                {
                    Title = "The Shawshank Redemption",
                    Year = 1994,
                    Genre = drama,
                    Duration = 142,
                    Details = new MovieDetails
                    {
                        Synopsis = "En oskyldigt dömd bankman bygger vänskap och hopp i ett fängelse.",
                        Language = "English",
                        Budget = 25000000m
                    },
                    Reviews = new List<Review>
                    {
                        new Review { ReviewerName = "Sara", Comment = "Fantastisk historia.", Rating = 5 }
                    },
                    Actors = new List<Actor> { morgan, tim }
                },
                new Movie
                {
                    Title = "Inception",
                    Year = 2010,
                    Genre = sciFi,
                    Duration = 148,
                    Details = new MovieDetails
                    {
                        Synopsis = "En tjuv stjäl hemligheter genom att gå in i människors drömmar.",
                        Language = "English",
                        Budget = 160000000m
                    },
                    Reviews = new List<Review>
                    {
                        new Review { ReviewerName = "Johan", Comment = "Snurrigt men briljant.", Rating = 5 },
                        new Review { ReviewerName = "Lisa", Comment = "Lite för krångligt.", Rating = 3 }
                    },
                    Actors = new List<Actor> { leo }
                },
                new Movie
                {
                    Title = "Barbie",
                    Year = 2023,
                    Genre = comedy,
                    Duration = 114,
                    Details = new MovieDetails
                    {
                        Synopsis = "Barbie lämnar Barbieland och upptäcker den riktiga världen.",
                        Language = "English",
                        Budget = 145000000m
                    },
                    Reviews = new List<Review>
                    {
                        new Review { ReviewerName = "Maja", Comment = "Färgglad och rolig.", Rating = 4 }
                    },
                    Actors = new List<Actor> { margot }
                },
                new Movie
                {
                    Title = "Catch Me If You Can",
                    Year = 2002,
                    Genre = drama,
                    Duration = 141,
                    Details = new MovieDetails
                    {
                        Synopsis = "En ung bedragare jagas av en FBI-agent över hela landet.",
                        Language = "English",
                        Budget = 52000000m
                    },
                    Reviews = new List<Review>
                    {
                        new Review { ReviewerName = "Olle", Comment = "Underhållande från start till slut.", Rating = 4 }
                    },
                    Actors = new List<Actor> { tomHanks, leo }
                }
            };

            context.Movie.AddRange(movies);
            context.SaveChanges();
        }
    }
}