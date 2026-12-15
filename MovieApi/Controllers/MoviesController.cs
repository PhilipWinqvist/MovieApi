using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieCore.DTOs;
using MovieCore.Models;
using MovieData;

[Route("api/[controller]")]
[ApiController]
public class MoviesController : ControllerBase
{
    private readonly MovieContext _context;
    public MoviesController(MovieContext context)
    {
        _context = context;
    }

    // GET: api/movies
    // GET: api/movies?genre=Drama&year=1994
    // GET: api/movies?actor=Tom+Hanks
    [HttpGet]
    public async Task<ActionResult<IEnumerable<MovieDto>>> GetMovies(string? genre, int? year, string? actor)
    {
        var query = _context.Movie.AsQueryable();

        if (!string.IsNullOrWhiteSpace(genre))
        {
            query = query.Where(m => m.Genre == genre);
        }

        if (year.HasValue)
        {
            query = query.Where(m => m.Year == year.Value);
        }

        if (!string.IsNullOrWhiteSpace(actor))
        {
            query = query.Where(m => m.Actors.Any(a => a.Name == actor));
        }

        var movies = await query
            .Select(m => new MovieDto
            {
                Id = m.Id,
                Title = m.Title,
                Year = m.Year,
                Genre = m.Genre,
                Duration = m.Duration
            })
            .ToListAsync();

        return Ok(movies);
    }

    // GET: api/movies/1
    // GET: api/movies/1?withActors=true
    [HttpGet("{id}")]
    public async Task<IActionResult> GetMovie(int id, bool withActors = false)
    {
        if (withActors)
        {
            var movieWithActors = await _context.Movie
                .Where(m => m.Id == id)
                .Select(m => new MovieDetailDto
                {
                    Id = m.Id,
                    Title = m.Title,
                    Year = m.Year,
                    Genre = m.Genre,
                    Duration = m.Duration,
                    Actors = m.Actors.Select(a => new ActorDto
                    {
                        Id = a.Id,
                        Name = a.Name,
                        BirthYear = a.BirthYear
                    }).ToList()
                })
                .FirstOrDefaultAsync();

            if (movieWithActors == null)
            {
                return NotFound();
            }

            return Ok(movieWithActors);
        }

        var movie = await _context.Movie
            .Where(m => m.Id == id)
            .Select(m => new MovieDto
            {
                Id = m.Id,
                Title = m.Title,
                Year = m.Year,
                Genre = m.Genre,
                Duration = m.Duration
            })
            .FirstOrDefaultAsync();

        if (movie == null)
        {
            return NotFound();
        }

        return Ok(movie);
    }

    // GET: api/movies/1/details
    [HttpGet("{id}/details")]
    public async Task<ActionResult<MovieDetailDto>> GetMovieDetails(int id)
    {
        var movie = await _context.Movie
            .Where(m => m.Id == id)
            .Select(m => new MovieDetailDto
            {
                Id = m.Id,
                Title = m.Title,
                Year = m.Year,
                Genre = m.Genre,
                Duration = m.Duration,
                Details = m.Details == null ? null : new MovieDetailsDto
                {
                    Synopsis = m.Details.Synopsis,
                    Language = m.Details.Language,
                    Budget = m.Details.Budget
                },
                Reviews = m.Reviews.Select(r => new ReviewDto
                {
                    Id = r.Id,
                    ReviewerName = r.ReviewerName,
                    Comment = r.Comment,
                    Rating = r.Rating
                }).ToList(),
                Actors = m.Actors.Select(a => new ActorDto
                {
                    Id = a.Id,
                    Name = a.Name,
                    BirthYear = a.BirthYear
                }).ToList()
            })
            .FirstOrDefaultAsync();

        if (movie == null)
        {
            return NotFound();
        }

        return Ok(movie);
    }

    // POST: api/movies
    [HttpPost]
    public async Task<ActionResult<MovieDto>> PostMovie(MovieCreateDto dto)
    {
        var movie = new Movie
        {
            Title = dto.Title,
            Year = dto.Year,
            Genre = dto.Genre,
            Duration = dto.Duration,
            Details = new MovieDetails
            {
                Synopsis = dto.Synopsis,
                Language = dto.Language,
                Budget = dto.Budget
            }
        };

        _context.Movie.Add(movie);
        await _context.SaveChangesAsync();

        var result = new MovieDto
        {
            Id = movie.Id,
            Title = movie.Title,
            Year = movie.Year,
            Genre = movie.Genre,
            Duration = movie.Duration
        };

        return CreatedAtAction("GetMovie", new { id = movie.Id }, result);
    }

    // PUT: api/movies/1
    [HttpPut("{id}")]
    public async Task<IActionResult> PutMovie(int id, MovieUpdateDto dto)
    {
        var movie = await _context.Movie
            .Include(m => m.Details)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (movie == null)
        {
            return NotFound();
        }

        movie.Title = dto.Title;
        movie.Year = dto.Year;
        movie.Genre = dto.Genre;
        movie.Duration = dto.Duration;

        if (movie.Details == null)
        {
            movie.Details = new MovieDetails();
        }

        movie.Details.Synopsis = dto.Synopsis;
        movie.Details.Language = dto.Language;
        movie.Details.Budget = dto.Budget;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/movies/1
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMovie(int id)
    {
        var movie = await _context.Movie.FindAsync(id);
        if (movie == null)
        {
            return NotFound();
        }

        _context.Movie.Remove(movie);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}