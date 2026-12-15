using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieCore.DTOs;
using MovieCore.Models;
using MovieData;

[Route("api")]
[ApiController]
public class ReviewsController : ControllerBase
{
    private readonly MovieContext _context;
    public ReviewsController(MovieContext context)
    {
        _context = context;
    }

    // GET: api/movies/1/reviews
    [HttpGet("movies/{movieId}/reviews")]
    public async Task<ActionResult<IEnumerable<ReviewDto>>> GetReviews(int movieId)
    {
        var movieExists = await _context.Movie.AnyAsync(m => m.Id == movieId);

        if (!movieExists)
        {
            return NotFound();
        }

        var reviews = await _context.Review
            .Where(r => r.MovieId == movieId)
            .Select(r => new ReviewDto
            {
                Id = r.Id,
                ReviewerName = r.ReviewerName,
                Comment = r.Comment,
                Rating = r.Rating
            })
            .ToListAsync();

        return Ok(reviews);
    }

    // POST: api/movies/1/reviews
    [HttpPost("movies/{movieId}/reviews")]
    public async Task<ActionResult<ReviewDto>> PostReview(int movieId, ReviewCreateDto dto)
    {
        var movieExists = await _context.Movie.AnyAsync(m => m.Id == movieId);

        if (!movieExists)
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

        _context.Review.Add(review);
        await _context.SaveChangesAsync();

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
        var review = await _context.Review.FindAsync(id);

        if (review == null)
        {
            return NotFound();
        }

        _context.Review.Remove(review);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}