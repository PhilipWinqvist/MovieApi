using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using MovieContracts;
using MovieCore.DTOs;
using MovieCore.Exceptions;

namespace MoviePresentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MoviesController : ControllerBase
    {
        private readonly IServiceManager _services;

        public MoviesController(IServiceManager services)
        {
            _services = services;
        }

        // GET: api/movies?genre=Drama&year=1994&actor=Tom+Hanks&page=1&pageSize=10
        [HttpGet]
        public async Task<ActionResult<PagedResult<MovieDto>>> GetMovies(
            string? genre, int? year, string? actor, [FromQuery] PagingParameters paging)
        {
            return Ok(await _services.Movies.GetMoviesAsync(genre, year, actor, paging));
        }

        // GET: api/movies/1?withActors=true
        [HttpGet("{id}")]
        public async Task<IActionResult> GetMovie(int id, bool withActors = false)
        {
            if (withActors)
            {
                return Ok(await _services.Movies.GetMovieWithActorsAsync(id));
            }

            return Ok(await _services.Movies.GetMovieAsync(id));
        }

        // GET: api/movies/1/details
        [HttpGet("{id}/details")]
        public async Task<ActionResult<MovieDetailDto>> GetMovieDetails(int id)
        {
            return Ok(await _services.Movies.GetMovieDetailsAsync(id));
        }

        // POST: api/movies
        [HttpPost]
        public async Task<ActionResult<MovieDto>> PostMovie(MovieCreateDto dto)
        {
            var result = await _services.Movies.CreateMovieAsync(dto);

            return CreatedAtAction(nameof(GetMovie), new { id = result.Id }, result);
        }

        // PUT: api/movies/1
        [HttpPut("{id}")]
        public async Task<IActionResult> PutMovie(int id, MovieUpdateDto dto)
        {
            await _services.Movies.UpdateMovieAsync(id, dto);

            return NoContent();
        }

        // PATCH: api/movies/1
        [HttpPatch("{id}")]
        public async Task<IActionResult> PatchMovie(int id, [FromBody] JsonPatchDocument<MoviePatchDto>? patchDoc)
        {
            if (patchDoc == null)
            {
                throw new BadRequestException("Ogiltigt patch-dokument.");
            }

            await _services.Movies.PatchMovieAsync(id, patchDoc);

            return NoContent();
        }

        // DELETE: api/movies/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMovie(int id)
        {
            await _services.Movies.DeleteMovieAsync(id);

            return NoContent();
        }
    }
}