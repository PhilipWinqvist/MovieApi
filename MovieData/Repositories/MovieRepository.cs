using Microsoft.EntityFrameworkCore;
using MovieCore.DomainContracts;
using MovieCore.Models;

namespace MovieData.Repositories
{
    public class MovieRepository : IMovieRepository
    {
        private readonly MovieContext _context;

        public MovieRepository(MovieContext context)
        {
            _context = context;
        }

        public async Task<(IEnumerable<Movie> Items, int TotalItems)> GetAllAsync(string? genre, int? year, string? actor, int page, int pageSize)
        {
            var query = _context.Movie.AsQueryable();

            if (!string.IsNullOrWhiteSpace(genre))
            {
                query = query.Where(m => m.Genre == genre);
            }

            if (year.HasValue)
            {
                query = query.Where(m => m.Year == year.Value);
            }

            if (!string.IsNullOrWhiteSpace(actor))
            {
                query = query.Where(m => m.Actors.Any(a => a.Name == actor));
            }

            var totalItems = await query.CountAsync();

            var items = await query
                .OrderBy(m => m.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalItems);
        }

        public async Task<Movie?> GetAsync(int id, bool includeAll = false)
        {
            var query = _context.Movie.AsQueryable();

            if (includeAll)
            {
                query = query
                    .Include(m => m.Details)
                    .Include(m => m.Reviews)
                    .Include(m => m.Actors);
            }

            return await query.FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task<bool> AnyAsync(int id)
        {
            return await _context.Movie.AnyAsync(m => m.Id == id);
        }

        public void Add(Movie movie) => _context.Movie.Add(movie);

        public void Update(Movie movie) => _context.Movie.Update(movie);

        public void Remove(Movie movie) => _context.Movie.Remove(movie);
    }
}