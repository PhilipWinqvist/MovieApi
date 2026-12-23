namespace MovieCore.DTOs
{
    /// <summary>
    /// En skådespelare.
    /// </summary>
    public class ActorDto
    {
        /// <summary>Skådespelarens id.</summary>
        public int Id { get; set; }

        /// <summary>Skådespelarens namn.</summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>Födelseår.</summary>
        public int BirthYear { get; set; }
    }
}