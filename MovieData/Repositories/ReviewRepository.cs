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

        public async Task<IEnumerable<Review>> GetByMovieAsync(int movieId)
        {
            return await _context.Review.Where(r => r.MovieId == movieId).ToListAsync();
        }

        public async Task<Review?> GetAsync(int id)
        {
            return await _context.Review.FirstOrDefaultAsync(r => r.Id == id);
        }

        public void Add(Review review) => _context.Review.Add(review);

        public void Remove(Review review) => _context.Review.Remove(review);
    }
}