using Moq;
using MovieCore.DomainContracts;
using MovieCore.DTOs;
using MovieCore.Exceptions;
using MovieCore.Models;
using MovieServices;
using Xunit;

namespace MovieTests
{
    public class ServiceTests
    {
        private readonly Mock<IUnitOfWork> _uow = new();
        private readonly Mock<IMovieRepository> _movies = new();
        private readonly Mock<IReviewRepository> _reviews = new();
        private readonly Mock<IActorRepository> _actors = new();
        private readonly Mock<IGenreRepository> _genres = new();

        public ServiceTests()
        {
            _uow.Setup(u => u.Movies).Returns(_movies.Object);
            _uow.Setup(u => u.Reviews).Returns(_reviews.Object);
            _uow.Setup(u => u.Actors).Returns(_actors.Object);
            _uow.Setup(u => u.Genres).Returns(_genres.Object);
        }

        [Fact]
        public async Task GetMovieAsync_ThrowsNotFound_WhenMovieDoesNotExist()
        {
            _movies.Setup(m => m.GetAsync(99, It.IsAny<bool>())).ReturnsAsync((Movie?)null);
            var service = new MovieService(_uow.Object);

            await Assert.ThrowsAsync<NotFoundException>(() => service.GetMovieAsync(99));
        }

        [Fact]
        public async Task CreateMovieAsync_ThrowsBadRequest_WhenBudgetIsNegative()
        {
            var service = new MovieService(_uow.Object);
            var dto = new MovieCreateDto { Title = "Test", Genre = "Drama", Budget = -1 };

            await Assert.ThrowsAsync<BadRequestException>(() => service.CreateMovieAsync(dto));
        }

        [Fact]
        public async Task CreateMovieAsync_ThrowsConflict_WhenTitleAlreadyExists()
        {
            _genres.Setup(g => g.GetByNameAsync("Drama")).ReturnsAsync(new Genre { Id = 1, Name = "Drama" });
            _movies.Setup(m => m.TitleExistsAsync("Inception", It.IsAny<int?>())).ReturnsAsync(true);
            var service = new MovieService(_uow.Object);
            var dto = new MovieCreateDto { Title = "Inception", Genre = "Drama", Budget = 100 };

            await Assert.ThrowsAsync<ConflictException>(() => service.CreateMovieAsync(dto));
        }

        [Fact]
        public async Task CreateReviewAsync_ThrowsBadRequest_WhenMovieHasTenReviews()
        {
            var movie = new Movie { Id = 1, Year = DateTime.UtcNow.Year, Genre = new Genre { Name = "Drama" } };
            _movies.Setup(m => m.GetAsync(1, It.IsAny<bool>())).ReturnsAsync(movie);
            _reviews.Setup(r => r.GetByMovieAsync(1, 1, 1))
                .ReturnsAsync(((IEnumerable<Review>)new List<Review>(), 10));
            var service = new ReviewService(_uow.Object);
            var dto = new ReviewCreateDto { ReviewerName = "A", Comment = "B", Rating = 3 };

            await Assert.ThrowsAsync<BadRequestException>(() => service.CreateReviewAsync(1, dto));
        }

        [Fact]
        public async Task CreateReviewAsync_ThrowsBadRequest_WhenOldMovieHasFiveReviews()
        {
            var movie = new Movie { Id = 1, Year = 1994, Genre = new Genre { Name = "Drama" } };
            _movies.Setup(m => m.GetAsync(1, It.IsAny<bool>())).ReturnsAsync(movie);
            _reviews.Setup(r => r.GetByMovieAsync(1, 1, 1))
                .ReturnsAsync(((IEnumerable<Review>)new List<Review>(), 5));
            var service = new ReviewService(_uow.Object);
            var dto = new ReviewCreateDto { ReviewerName = "A", Comment = "B", Rating = 3 };

            await Assert.ThrowsAsync<BadRequestException>(() => service.CreateReviewAsync(1, dto));
        }

        [Fact]
        public async Task AddActorToMovieAsync_ThrowsConflict_WhenActorAlreadyLinked()
        {
            var actor = new Actor { Id = 5, Name = "Tom Hanks" };
            var movie = new Movie
            {
                Id = 1,
                Genre = new Genre { Name = "Drama" },
                Actors = new List<Actor> { actor }
            };
            _movies.Setup(m => m.GetAsync(1, It.IsAny<bool>())).ReturnsAsync(movie);
            _actors.Setup(a => a.GetAsync(5)).ReturnsAsync(actor);
            var service = new ActorService(_uow.Object);

            await Assert.ThrowsAsync<ConflictException>(() => service.AddActorToMovieAsync(1, 5));
        }
    }
}