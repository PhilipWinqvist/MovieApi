using System.ComponentModel.DataAnnotations;

namespace MovieCore.DTOs
{
    /// <summary>
    /// Uppgifter för att ersätta en films data.
    /// </summary>
    public class MovieUpdateDto
    {
        /// <summary>Filmens titel. Måste vara unik.</summary>
        /// <example>Toy Story</example>
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        /// <summary>Utgivningsår (1888-2100).</summary>
        /// <example>1995</example>
        [Range(1888, 2100)]
        public int Year { get; set; }

        /// <summary>Namnet på en befintlig genre.</summary>
        /// <example>Animation</example>
        [Required]
        public string Genre { get; set; } = string.Empty;

        /// <summary>Speltid i minuter (1-600).</summary>
        /// <example>81</example>
        [Range(1, 600)]
        public int Duration { get; set; }

        /// <summary>Kort handling.</summary>
        /// <example>Leksaker kommer till liv när ingen ser på.</example>
        [Required]
        public string Synopsis { get; set; } = string.Empty;

        /// <summary>Språk.</summary>
        /// <example>English</example>
        [Required]
        public string Language { get; set; } = string.Empty;

        /// <summary>Budget. Får inte vara negativ.</summary>
        /// <example>30000000</example>
        [Range(0, double.MaxValue)]
        public decimal Budget { get; set; }
    }
}