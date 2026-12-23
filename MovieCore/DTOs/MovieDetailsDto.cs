namespace MovieCore.DTOs
{
    /// <summary>
    /// Handling, språk och budget för en film.
    /// </summary>
    public class MovieDetailsDto
    {
        /// <summary>Kort handling.</summary>
        public string Synopsis { get; set; } = string.Empty;

        /// <summary>Språk.</summary>
        public string Language { get; set; } = string.Empty;

        /// <summary>Budget.</summary>
        public decimal Budget { get; set; }
    }
}