using Microsoft.AspNetCore.Mvc;
using MovieCore.DomainContracts;
using MovieCore.DTOs;
using MovieCore.Models;

[Route("api/[controller]")]
[ApiController]
public class MoviesController : ControllerBase
{
    private readonly IUnitOfWork _uow;
    public MoviesController(IUnitOfWork uow)
    {
        _uow = uow;
    }

    // GET: api/movies?genre=Drama&year=1994&actor=Tom+Hanks&page=1&pageSize=10
    [HttpGet]
    public async Task<ActionResult<PagedResult<MovieDto>>> GetMovies(
        string? genre, int? year, string? actor, [FromQuery] PagingParameters paging)
    {
        var (movies, totalItems) = await _uow.Movies.GetAllAsync(genre, year, actor, paging.Page, paging.PageSize);

        var data = movies.Select(m => new MovieDto
        {
            Id = m.Id,
            Title = m.Title,
            Year = m.Year,
            Genre = m.Genre.Name,
            Duration = m.Duration
        }).ToList();

        return Ok(PagedResult<MovieDto>.Create(data, totalItems, paging.Page, paging.PageSize));
    }

    // GET: api/movies/1?withActors=true
    [HttpGet("{id}")]
    public async Task<IActionResult> GetMovie(int id, bool withActors = false)
    {
        var movie = await _uow.Movies.GetAsync(id, includeAll: withActors);

        if (movie == null)
        {
            return NotFound();
        }

        if (withActors)
        {
            return Ok(new MovieDetailDto
            {
                Id = movie.Id,
                Title = movie.Title,
                Year = movie.Year,
                Genre = movie.Genre.Name,
                Duration = movie.Duration,
                Actors = movie.Actors.Select(a => new ActorDto
                {
                    Id = a.Id,
                    Name = a.Name,
                    BirthYear = a.BirthYear
                }).ToList()
            });
        }

        return Ok(new MovieDto
        {
            Id = movie.Id,
            Title = movie.Title,
            Year = movie.Year,
            Genre = movie.Genre.Name,
            Duration = movie.Duration
        });
    }

    // GET: api/movies/1/details
    [HttpGet("{id}/details")]
    public async Task<ActionResult<MovieDetailDto>> GetMovieDetails(int id)
    {
        var movie = await _uow.Movies.GetAsync(id, includeAll: true);

        if (movie == null)
        {
            return NotFound();
        }

        return Ok(new MovieDetailDto
        {
            Id = movie.Id,
            Title = movie.Title,
            Year = movie.Year,
            Genre = movie.Genre.Name,
            Duration = movie.Duration,
            Details = movie.Details == null ? null : new MovieDetailsDto
            {
                Synopsis = movie.Details.Synopsis,
                Language = movie.Details.Language,
                Budget = movie.Details.Budget
            },
            Reviews = movie.Reviews.Select(r => new ReviewDto
            {
                Id = r.Id,
                ReviewerName = r.ReviewerName,
                Comment = r.Comment,
                Rating = r.Rating
            }).ToList(),
            Actors = movie.Actors.Select(a => new ActorDto
            {
                Id = a.Id,
                Name = a.Name,
                BirthYear = a.BirthYear
            }).ToList()
        });
    }

    // POST: api/movies
    [HttpPost]
    public async Task<ActionResult<MovieDto>> PostMovie(MovieCreateDto dto)
    {
        var genre = await _uow.Genres.GetByNameAsync(dto.Genre);

        if (genre == null)
        {
            return Problem(
                title: "Genre not found",
                detail: $"Genren '{dto.Genre}' finns inte. Skapa filmen med en befintlig genre.",
                statusCode: StatusCodes.Status400BadRequest);
        }

        var movie = new Movie
        {
            Title = dto.Title,
            Year = dto.Year,
            Duration = dto.Duration,
            Genre = genre,
            Details = new MovieDetails
            {
                Synopsis = dto.Synopsis,
                Language = dto.Language,
                Budget = dto.Budget
            }
        };

        _uow.Movies.Add(movie);
        await _uow.CompleteAsync();

        var result = new MovieDto
        {
            Id = movie.Id,
            Title = movie.Title,
            Year = movie.Year,
            Genre = genre.Name,
            Duration = movie.Duration
        };

        return CreatedAtAction("GetMovie", new { id = movie.Id }, result);
    }

    // PUT: api/movies/1
    [HttpPut("{id}")]
    public async Task<IActionResult> PutMovie(int id, MovieUpdateDto dto)
    {
        var movie = await _uow.Movies.GetAsync(id, includeAll: true);

        if (movie == null)
        {
            return NotFound();
        }

        var genre = await _uow.Genres.GetByNameAsync(dto.Genre);

        if (genre == null)
        {
            return Problem(
                title: "Genre not found",
                detail: $"Genren '{dto.Genre}' finns inte.",
                statusCode: StatusCodes.Status400BadRequest);
        }

        movie.Title = dto.Title;
        movie.Year = dto.Year;
        movie.Duration = dto.Duration;
        movie.Genre = genre;
        movie.GenreId = genre.Id;

        movie.Details ??= new MovieDetails();
        movie.Details.Synopsis = dto.Synopsis;
        movie.Details.Language = dto.Language;
        movie.Details.Budget = dto.Budget;

        await _uow.CompleteAsync();

        return NoContent();
    }

    // DELETE: api/movies/1
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMovie(int id)
    {
        var movie = await _uow.Movies.GetAsync(id);

        if (movie == null)
        {
            return NotFound();
        }

        _uow.Movies.Remove(movie);
        await _uow.CompleteAsync();

        return NoContent();
    }
}