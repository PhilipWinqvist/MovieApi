namespace MovieCore.DTOs
{
    public class PagedResult<T>
    {
        public List<T> Data { get; set; } = new();
        public PagingMeta Meta { get; set; } = new();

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

    public class PagingMeta
    {
        public int TotalItems { get; set; }
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public int PageSize { get; set; }
    }
}