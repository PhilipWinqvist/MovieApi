using MovieCore.Models;

namespace MovieCore.DomainContracts
{
    public interface IReviewRepository
    {
        Task<(IEnumerable<Review> Items, int TotalItems)> GetByMovieAsync(int movieId, int page, int pageSize);
        Task<Review?> GetAsync(int id);
        void Add(Review review);
        void Remove(Review review);
    }
}