using MovieCore.DomainContracts;

namespace MovieData.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly MovieContext _context;

        public IMovieRepository Movies { get; }
        public IReviewRepository Reviews { get; }
        public IActorRepository Actors { get; }
        public IGenreRepository Genres { get; }

        public UnitOfWork(MovieContext context)
        {
            _context = context;
            Movies = new MovieRepository(context);
            Reviews = new ReviewRepository(context);
            Actors = new ActorRepository(context);
            Genres = new GenreRepository(context);
        }

        public async Task CompleteAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}