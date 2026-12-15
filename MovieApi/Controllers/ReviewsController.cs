using Microsoft.AspNetCore.Mvc;
using MovieCore.DomainContracts;
using MovieCore.DTOs;
using MovieCore.Models;

[Route("api")]
[ApiController]
public class ReviewsController : ControllerBase
{
    private readonly IUnitOfWork _uow;
    public ReviewsController(IUnitOfWork uow)
    {
        _uow = uow;
    }

    // GET: api/movies/1/reviews
    [HttpGet("movies/{movieId}/reviews")]
    public async Task<ActionResult<IEnumerable<ReviewDto>>> GetReviews(int movieId)
    {
        if (!await _uow.Movies.AnyAsync(movieId))
        {
            return NotFound();
        }

        var reviews = await _uow.Reviews.GetByMovieAsync(movieId);

        return Ok(reviews.Select(r => new ReviewDto
        {
            Id = r.Id,
            ReviewerName = r.ReviewerName,
            Comment = r.Comment,
            Rating = r.Rating
        }));
    }

    // POST: api/movies/1/reviews
    [HttpPost("movies/{movieId}/reviews")]
    public async Task<ActionResult<ReviewDto>> PostReview(int movieId, ReviewCreateDto dto)
    {
        if (!await _uow.Movies.AnyAsync(movieId))
        {
            return NotFound();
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

        var result = new ReviewDto
        {
            Id = review.Id,
            ReviewerName = review.ReviewerName,
            Comment = review.Comment,
            Rating = review.Rating
        };

        return CreatedAtAction("GetReviews", new { movieId }, result);
    }

    // DELETE: api/reviews/1
    [HttpDelete("reviews/{id}")]
    public async Task<IActionResult> DeleteReview(int id)
    {
        var review = await _uow.Reviews.GetAsync(id);

        if (review == null)
        {
            return NotFound();
        }

        _uow.Reviews.Remove(review);
        await _uow.CompleteAsync();

        return NoContent();
    }
}