using Microsoft.EntityFrameworkCore;
using MovieCore.DomainContracts;
using MovieCore.Models;

namespace MovieData.Repositories
{
    public class ReviewRepository : IReviewRepository
    {
        private readonly MovieContext _context;

        public ReviewRepository(MovieContext context)
        {
            _context = context;
        }

        public async Task<(IEnumerable<Review> Items, int TotalItems)> GetByMovieAsync(int movieId, int page, int pageSize)
        {
            var query = _context.Review.Where(r => r.MovieId == movieId);

            var totalItems = await query.CountAsync();

            var items = await query
                .OrderBy(r => r.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalItems);
        }

        public async Task<Review?> GetAsync(int id)
        {
            return await _context.Review.FirstOrDefaultAsync(r => r.Id == id);
        }

        public void Add(Review review) => _context.Review.Add(review);

        public void Remove(Review review) => _context.Review.Remove(review);
    }
}