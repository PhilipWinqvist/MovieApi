namespace MovieCore.DTOs
{
    /// <summary>
    /// Parametrar för sidindelning. Standard är 10 per sida och max är 100.
    /// </summary>
    public class PagingParameters
    {
        private const int MaxPageSize = 100;
        private const int DefaultPageSize = 10;

        private int _page = 1;
        private int _pageSize = DefaultPageSize;

        /// <summary>Sidnummer, börjar på 1.</summary>
        public int Page
        {
            get => _page;
            set => _page = value < 1 ? 1 : value;
        }

        /// <summary>Antal objekt per sida (standard 10, max 100).</summary>
        public int PageSize
        {
            get => _pageSize;
            set => _pageSize = value < 1 ? DefaultPageSize : (value > MaxPageSize ? MaxPageSize : value);
        }
    }
}