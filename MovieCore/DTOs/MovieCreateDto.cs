using System.ComponentModel.DataAnnotations;

namespace MovieCore.DTOs
{
    public class MovieCreateDto
    {
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Range(1888, 2100)]
        public int Year { get; set; }

        [Required]
        public string Genre { get; set; } = string.Empty;

        [Range(1, 600)]
        public int Duration { get; set; }

        [Required]
        public string Synopsis { get; set; } = string.Empty;

        [Required]
        public string Language { get; set; } = string.Empty;

        [Range(0, double.MaxValue)]
        public decimal Budget { get; set; }
    }
}