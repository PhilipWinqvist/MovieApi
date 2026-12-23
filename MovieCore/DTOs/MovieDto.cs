namespace MovieCore.DTOs
{
    /// <summary>
    /// Sammanfattad vy av en film.
    /// </summary>
    public class MovieDto
    {
        /// <summary>Filmens id.</summary>
        public int Id { get; set; }

        /// <summary>Filmens titel.</summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>Utgivningsår.</summary>
        public int Year { get; set; }

        /// <summary>Genrens namn.</summary>
        public string Genre { get; set; } = string.Empty;

        /// <summary>Speltid i minuter.</summary>
        public int Duration { get; set; }
    }
}