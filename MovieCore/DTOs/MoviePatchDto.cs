using System.ComponentModel.DataAnnotations;

namespace MovieCore.DTOs
{
    /// <summary>
    /// Fält som kan ändras delvis med PATCH. Sökvägar i patch-dokumentet är till exempel /title och /budget.
    /// </summary>
    public class MoviePatchDto
    {
        /// <summary>Filmens titel.</summary>
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        /// <summary>Utgivningsår (1888-2100).</summary>
        [Range(1888, 2100)]
        public int Year { get; set; }

        /// <summary>Namnet på en befintlig genre.</summary>
        [Required]
        public string Genre { get; set; } = string.Empty;

        /// <summary>Speltid i minuter (1-600).</summary>
        [Range(1, 600)]
        public int Duration { get; set; }

        /// <summary>Kort handling.</summary>
        [Required]
        public string Synopsis { get; set; } = string.Empty;

        /// <summary>Språk.</summary>
        [Required]
        public string Language { get; set; } = string.Empty;

        /// <summary>Budget. Får inte vara negativ.</summary>
        [Range(0, double.MaxValue)]
        public decimal Budget { get; set; }
    }
}