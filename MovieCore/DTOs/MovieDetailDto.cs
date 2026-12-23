namespace MovieCore.DTOs
{
    /// <summary>
    /// Detaljerad vy av en film, med detaljer, recensioner och skådespelare.
    /// </summary>
    public class MovieDetailDto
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

        /// <summary>Handling, språk och budget.</summary>
        public MovieDetailsDto? Details { get; set; }

        /// <summary>Filmens recensioner.</summary>
        public List<ReviewDto> Reviews { get; set; } = new();

        /// <summary>Filmens skådespelare.</summary>
        public List<ActorDto> Actors { get; set; } = new();
    }
}