namespace MovieCore.Models
{
    public class Movie
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int Year { get; set; }
        public int Duration { get; set; }

        // N:1 med Genre
        public int GenreId { get; set; }
        public Genre Genre { get; set; } = null!;

        // 1:1 med MovieDetails
        public MovieDetails? Details { get; set; }

        // 1:M med Review
        public List<Review> Reviews { get; set; } = new();

        // N:M med Actor
        public List<Actor> Actors { get; set; } = new();
    }
}