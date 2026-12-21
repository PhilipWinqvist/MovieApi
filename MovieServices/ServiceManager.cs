using MovieContracts;
using MovieCore.DomainContracts;

namespace MovieServices
{
    public class ServiceManager : IServiceManager
    {
        private readonly Lazy<IMovieService> _movies;
        private readonly Lazy<IActorService> _actors;
        private readonly Lazy<IReviewService> _reviews;

        public ServiceManager(IUnitOfWork uow)
        {
            _movies = new Lazy<IMovieService>(() => new MovieService(uow));
            _actors = new Lazy<IActorService>(() => new ActorService(uow));
            _reviews = new Lazy<IReviewService>(() => new ReviewService(uow));
        }

        public IMovieService Movies => _movies.Value;
        public IActorService Actors => _actors.Value;
        public IReviewService Reviews => _reviews.Value;
    }
}