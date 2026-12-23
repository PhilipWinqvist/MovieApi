namespace MovieCore.DTOs
{
    /// <summary>
    /// En sida med resultat och metadata om sidindelningen.
    /// </summary>
    /// <typeparam name="T">Typen av objekt på sidan.</typeparam>
    public class PagedResult<T>
    {
        /// <summary>Objekten på den aktuella sidan.</summary>
        public List<T> Data { get; set; } = new();

        /// <summary>Metadata om sidindelningen.</summary>
        public PagingMeta Meta { get; set; } = new();

        /// <summary>Skapar ett sidindelat resultat.</summary>
        public static PagedResult<T> Create(List<T> data, int totalItems, int page, int pageSize)
        {
            return new PagedResult<T>
            {
                Data = data,
                Meta = new PagingMeta
                {
                    TotalItems = totalItems,
                    CurrentPage = page,
                    TotalPages = (int)Math.Ceiling(totalItems / (double)pageSize),
                    PageSize = pageSize
                }
            };
        }
    }

    /// <summary>
    /// Metadata om sidindelning.
    /// </summary>
    public class PagingMeta
    {
        /// <summary>Totalt antal objekt.</summary>
        public int TotalItems { get; set; }

        /// <summary>Nuvarande sida.</summary>
        public int CurrentPage { get; set; }

        /// <summary>Totalt antal sidor.</summary>
        public int TotalPages { get; set; }

        /// <summary>Nuvarande sidstorlek.</summary>
        public int PageSize { get; set; }
    }
}