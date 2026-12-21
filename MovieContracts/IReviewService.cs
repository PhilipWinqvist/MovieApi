using MovieCore.DTOs;

namespace MovieContracts
{
    public interface IReviewService
    {
        Task<PagedResult<ReviewDto>> GetReviewsAsync(int movieId, PagingParameters paging);
        Task<ReviewDto> CreateReviewAsync(int movieId, ReviewCreateDto dto);
        Task DeleteReviewAsync(int id);
    }
}