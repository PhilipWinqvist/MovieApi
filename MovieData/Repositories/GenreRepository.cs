using Microsoft.EntityFrameworkCore;
using MovieCore.DomainContracts;
using MovieCore.Models;

namespace MovieData.Repositories
{
    public class GenreRepository : IGenreRepository
    {
        private readonly MovieContext _context;

        public GenreRepository(MovieContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Genre>> GetAllAsync()
        {
            return await _context.Genre.ToListAsync();
        }

        public async Task<Genre?> GetByNameAsync(string name)
        {
            return await _context.Genre.FirstOrDefaultAsync(g => g.Name == name);
        }
    }
}