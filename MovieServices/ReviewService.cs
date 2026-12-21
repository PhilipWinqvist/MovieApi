using MovieContracts;
using MovieCore.DomainContracts;
using MovieCore.DTOs;
using MovieCore.Exceptions;
using MovieCore.Models;

namespace MovieServices
{
    public class ReviewService : IReviewService
    {
        private const int MaxReviews = 10;
        private const int MaxReviewsOldMovie = 5;
        private const int OldMovieAgeYears = 20;

        private readonly IUnitOfWork _uow;

        public ReviewService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<PagedResult<ReviewDto>> GetReviewsAsync(int movieId, PagingParameters paging)
        {
            if (!await _uow.Movies.AnyAsync(movieId))
            {
                throw new NotFoundException($"Filmen med id {movieId} finns inte.");
            }

            var (reviews, totalItems) = await _uow.Reviews.GetByMovieAsync(movieId, paging.Page, paging.PageSize);
            var data = reviews.Select(ToDto).ToList();

            return PagedResult<ReviewDto>.Create(data, totalItems, paging.Page, paging.PageSize);
        }

        public async Task<ReviewDto> CreateReviewAsync(int movieId, ReviewCreateDto dto)
        {
            var movie = await _uow.Movies.GetAsync(movieId)
                ?? throw new NotFoundException($"Filmen med id {movieId} finns inte.");

            var (_, currentCount) = await _uow.Reviews.GetByMovieAsync(movieId, 1, 1);

            var isOld = DateTime.UtcNow.Year - movie.Year > OldMovieAgeYears;
            var limit = isOld ? MaxReviewsOldMovie : MaxReviews;

            if (currentCount >= limit)
            {
                throw new BadRequestException(isOld
                    ? "En film som är äldre än 20 år får max ha 5 recensioner."
                    : "En film får max ha 10 recensioner.");
            }

            var review = new Review
            {
                ReviewerName = dto.ReviewerName,
                Comment = dto.Comment,
                Rating = dto.Rating,
                MovieId = movieId
            };

            _uow.Reviews.Add(review);
            await _uow.CompleteAsync();

            return ToDto(review);
        }

        public async Task DeleteReviewAsync(int id)
        {
            var review = await _uow.Reviews.GetAsync(id)
                ?? throw new NotFoundException($"Recensionen med id {id} finns inte.");

            _uow.Reviews.Remove(review);
            await _uow.CompleteAsync();
        }

        private static ReviewDto ToDto(Review r) => new()
        {
            Id = r.Id,
            ReviewerName = r.ReviewerName,
            Comment = r.Comment,
            Rating = r.Rating
        };
    }
}