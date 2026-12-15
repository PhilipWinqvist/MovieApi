namespace MovieCore.Models
{
    public class Movie
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int Year { get; set; }
        public string Genre { get; set; } = string.Empty;
        public int Duration { get; set; }

        // 1:1 med MovieDetails
        public MovieDetails? Details { get; set; }

        // 1:M med Review
        public List<Review> Reviews { get; set; } = new();

        // N:M med Actor (EF Core skapar kopplingstabellen MovieActor automatiskt)
        public List<Actor> Actors { get; set; } = new();
    }
}