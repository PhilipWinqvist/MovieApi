using Microsoft.EntityFrameworkCore;
using MovieCore.DomainContracts;
using MovieCore.Models;

namespace MovieData.Repositories
{
    public class ActorRepository : IActorRepository
    {
        private readonly MovieContext _context;

        public ActorRepository(MovieContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Actor>> GetAllAsync()
        {
            return await _context.Actor.ToListAsync();
        }

        public async Task<Actor?> GetAsync(int id)
        {
            return await _context.Actor.FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<bool> AnyAsync(int id)
        {
            return await _context.Actor.AnyAsync(a => a.Id == id);
        }

        public void Add(Actor actor) => _context.Actor.Add(actor);

        public void Update(Actor actor) => _context.Actor.Update(actor);

        public void Remove(Actor actor) => _context.Actor.Remove(actor);
    }
}