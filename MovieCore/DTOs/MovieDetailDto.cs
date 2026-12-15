namespace MovieCore.DTOs
{
    public class MovieDetailDto
    {
        // Filmdata
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int Year { get; set; }
        public string Genre { get; set; } = string.Empty;
        public int Duration { get; set; }

        // MovieDetails
        public MovieDetailsDto? Details { get; set; }

        // Recensioner och skådespelare
        public List<ReviewDto> Reviews { get; set; } = new();
        public List<ActorDto> Actors { get; set; } = new();
    }
}