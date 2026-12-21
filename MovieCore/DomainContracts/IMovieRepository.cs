using MovieCore.Models;

namespace MovieCore.DomainContracts
{
    public interface IMovieRepository
    {
        Task<(IEnumerable<Movie> Items, int TotalItems)> GetAllAsync(string? genre, int? year, string? actor, int page, int pageSize);
        Task<Movie?> GetAsync(int id, bool includeAll = false);
        Task<bool> AnyAsync(int id);
        Task<bool> TitleExistsAsync(string title, int? excludeId = null);
        void Add(Movie movie);
        void Update(Movie movie);
        void Remove(Movie movie);
    }
}