namespace MovieCore.DTOs
{
    /// <summary>
    /// En recension av en film.
    /// </summary>
    public class ReviewDto
    {
        /// <summary>Recensionens id.</summary>
        public int Id { get; set; }

        /// <summary>Recensentens namn.</summary>
        public string ReviewerName { get; set; } = string.Empty;

        /// <summary>Kommentar.</summary>
        public string Comment { get; set; } = string.Empty;

        /// <summary>Betyg mellan 1 och 5.</summary>
        public int Rating { get; set; }
    }
}