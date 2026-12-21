using Microsoft.AspNetCore.Mvc;
using MovieContracts;
using MovieCore.DTOs;

namespace MoviePresentation.Controllers
{
    [Route("api")]
    [ApiController]
    public class ReviewsController : ControllerBase
    {
        private readonly IServiceManager _services;

        public ReviewsController(IServiceManager services)
        {
            _services = services;
        }

        // GET: api/movies/1/reviews?page=1&pageSize=10
        [HttpGet("movies/{movieId}/reviews")]
        public async Task<ActionResult<PagedResult<ReviewDto>>> GetReviews(int movieId, [FromQuery] PagingParameters paging)
        {
            return Ok(await _services.Reviews.GetReviewsAsync(movieId, paging));
        }

        // POST: api/movies/1/reviews
        [HttpPost("movies/{movieId}/reviews")]
        public async Task<ActionResult<ReviewDto>> PostReview(int movieId, ReviewCreateDto dto)
        {
            var result = await _services.Reviews.CreateReviewAsync(movieId, dto);

            return CreatedAtAction(nameof(GetReviews), new { movieId }, result);
        }

        // DELETE: api/reviews/1
        [HttpDelete("reviews/{id}")]
        public async Task<IActionResult> DeleteReview(int id)
        {
            await _services.Reviews.DeleteReviewAsync(id);

            return NoContent();
        }
    }
}