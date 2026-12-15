using System.ComponentModel.DataAnnotations;

namespace MovieCore.DTOs
{
    public class ActorUpdateDto
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Range(1850, 2100)]
        public int BirthYear { get; set; }
    }
}