using System.ComponentModel.DataAnnotations;

namespace MovieCore.DTOs
{
    /// <summary>
    /// Uppgifter för att skapa en recension.
    /// </summary>
    public class ReviewCreateDto
    {
        /// <summary>Recensentens namn.</summary>
        /// <example>Nils</example>
        [Required]
        [StringLength(100)]
        public string ReviewerName { get; set; } = string.Empty;

        /// <summary>Kommentar.</summary>
        /// <example>Såg den igen, fortfarande bra.</example>
        [Required]
        [StringLength(1000)]
        public string Comment { get; set; } = string.Empty;

        /// <summary>Betyg mellan 1 och 5.</summary>
        /// <example>5</example>
        [Range(1, 5)]
        public int Rating { get; set; }
    }
}