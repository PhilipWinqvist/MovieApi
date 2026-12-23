using System.ComponentModel.DataAnnotations;

namespace MovieCore.DTOs
{
    /// <summary>
    /// Uppgifter för att uppdatera en skådespelare.
    /// </summary>
    public class ActorUpdateDto
    {
        /// <summary>Skådespelarens namn.</summary>
        /// <example>Tom Cruise</example>
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        /// <summary>Födelseår (1850-2100).</summary>
        /// <example>1962</example>
        [Range(1850, 2100)]
        public int BirthYear { get; set; }
    }
}