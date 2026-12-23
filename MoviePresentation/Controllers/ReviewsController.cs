using Microsoft.AspNetCore.Mvc;
using MovieContracts;
using MovieCore.DTOs;

namespace MoviePresentation.Controllers
{
    /// <summary>
    /// Hanterar recensioner.
    /// </summary>
    [Route("api")]
    [ApiController]
    public class ReviewsController : ControllerBase
    {
        private readonly IServiceManager _services;

        public ReviewsController(IServiceManager services)
        {
            _services = services;
        }

        /// <summary>
        /// Hämtar en sida med recensioner för en film.
        /// </summary>
        /// <param name="movieId">Filmens id.</param>
        /// <param name="paging">Sida och sidstorlek (standard 10, max 100).</param>
        /// <response code="200">Recensionerna hämtades.</response>
        /// <response code="404">Filmen finns inte.</response>
        [HttpGet("movies/{movieId}/reviews")]
        public async Task<ActionResult<PagedResult<ReviewDto>>> GetReviews(int movieId, [FromQuery] PagingParameters paging)
        {
            return Ok(await _services.Reviews.GetReviewsAsync(movieId, paging));
        }

        /// <summary>
        /// Lägger till en recension på en film.
        /// </summary>
        /// <remarks>
        /// En film får max ha 10 recensioner, och max 5 om den är äldre än 20 år.
        /// </remarks>
        /// <param name="movieId">Filmens id.</param>
        /// <param name="dto">Recensionens uppgifter.</param>
        /// <response code="201">Recensionen skapades.</response>
        /// <response code="400">Ogiltiga uppgifter eller maxgränsen är nådd.</response>
        /// <response code="404">Filmen finns inte.</response>
        [HttpPost("movies/{movieId}/reviews")]
        public async Task<ActionResult<ReviewDto>> PostReview(int movieId, ReviewCreateDto dto)
        {
            var result = await _services.Reviews.CreateReviewAsync(movieId, dto);

            return CreatedAtAction(nameof(GetReviews), new { movieId }, result);
        }

        /// <summary>
        /// Tar bort en recension.
        /// </summary>
        /// <param name="id">Recensionens id.</param>
        /// <response code="204">Recensionen togs bort.</response>
        /// <response code="404">Recensionen finns inte.</response>
        [HttpDelete("reviews/{id}")]
        public async Task<IActionResult> DeleteReview(int id)
        {
            await _services.Reviews.DeleteReviewAsync(id);

            return NoContent();
        }
    }
}