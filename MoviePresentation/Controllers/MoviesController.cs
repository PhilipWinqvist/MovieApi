using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using MovieContracts;
using MovieCore.DTOs;
using MovieCore.Exceptions;

namespace MoviePresentation.Controllers
{
    /// <summary>
    /// Hanterar filmer.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class MoviesController : ControllerBase
    {
        private readonly IServiceManager _services;

        public MoviesController(IServiceManager services)
        {
            _services = services;
        }

        /// <summary>
        /// Hämtar en sida med filmer, med valfri filtrering.
        /// </summary>
        /// <remarks>
        /// Exempel: <c>GET /api/movies?genre=Drama&amp;year=1994&amp;actor=Tom+Hanks&amp;page=1&amp;pageSize=10</c>.
        /// Standard är 10 filmer per sida och max är 100.
        /// </remarks>
        /// <param name="genre">Filtrera på genrens namn, till exempel Drama.</param>
        /// <param name="year">Filtrera på utgivningsår.</param>
        /// <param name="actor">Filtrera på skådespelarens fulla namn.</param>
        /// <param name="paging">Sida och sidstorlek.</param>
        /// <returns>Filmerna på sidan och metadata om sidindelningen.</returns>
        /// <response code="200">Filmerna hämtades.</response>
        [HttpGet]
        public async Task<ActionResult<PagedResult<MovieDto>>> GetMovies(
            string? genre, int? year, string? actor, [FromQuery] PagingParameters paging)
        {
            return Ok(await _services.Movies.GetMoviesAsync(genre, year, actor, paging));
        }

        /// <summary>
        /// Hämtar en film.
        /// </summary>
        /// <remarks>
        /// Lägg till <c>?withActors=true</c> för att få filmen med dess skådespelare.
        /// </remarks>
        /// <param name="id">Filmens id.</param>
        /// <param name="withActors">Ta med skådespelarna i svaret.</param>
        /// <response code="200">Filmen hämtades.</response>
        /// <response code="404">Filmen finns inte.</response>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetMovie(int id, bool withActors = false)
        {
            if (withActors)
            {
                return Ok(await _services.Movies.GetMovieWithActorsAsync(id));
            }

            return Ok(await _services.Movies.GetMovieAsync(id));
        }

        /// <summary>
        /// Hämtar en film med alla detaljer, recensioner och skådespelare.
        /// </summary>
        /// <param name="id">Filmens id.</param>
        /// <response code="200">Detaljerna hämtades.</response>
        /// <response code="404">Filmen finns inte.</response>
        [HttpGet("{id}/details")]
        public async Task<ActionResult<MovieDetailDto>> GetMovieDetails(int id)
        {
            return Ok(await _services.Movies.GetMovieDetailsAsync(id));
        }

        /// <summary>
        /// Skapar en ny film.
        /// </summary>
        /// <remarks>
        /// Genren måste redan finnas. Filmens titel måste vara unik.
        /// En dokumentär får inte ha en budget över en miljon.
        /// </remarks>
        /// <param name="dto">Uppgifter om filmen.</param>
        /// <response code="201">Filmen skapades.</response>
        /// <response code="400">Ogiltiga uppgifter eller genren finns inte.</response>
        /// <response code="409">Det finns redan en film med samma titel.</response>
        [HttpPost]
        public async Task<ActionResult<MovieDto>> PostMovie(MovieCreateDto dto)
        {
            var result = await _services.Movies.CreateMovieAsync(dto);

            return CreatedAtAction(nameof(GetMovie), new { id = result.Id }, result);
        }

        /// <summary>
        /// Ersätter en films uppgifter.
        /// </summary>
        /// <param name="id">Filmens id.</param>
        /// <param name="dto">De nya uppgifterna.</param>
        /// <response code="204">Filmen uppdaterades.</response>
        /// <response code="400">Ogiltiga uppgifter eller genren finns inte.</response>
        /// <response code="404">Filmen finns inte.</response>
        /// <response code="409">Det finns redan en film med samma titel.</response>
        [HttpPut("{id}")]
        public async Task<IActionResult> PutMovie(int id, MovieUpdateDto dto)
        {
            await _services.Movies.UpdateMovieAsync(id, dto);

            return NoContent();
        }

        /// <summary>
        /// Uppdaterar delar av en film och dess detaljer.
        /// </summary>
        /// <remarks>
        /// Skicka med <c>Content-Type: application/json-patch+json</c>. Exempel:
        ///
        ///     [
        ///       { "op": "replace", "path": "/title", "value": "Ny titel" },
        ///       { "op": "replace", "path": "/budget", "value": 30000000 }
        ///     ]
        /// </remarks>
        /// <param name="id">Filmens id.</param>
        /// <param name="patchDoc">Ändringarna i JSON Patch-format.</param>
        /// <response code="204">Filmen uppdaterades.</response>
        /// <response code="400">Ogiltigt patch-dokument eller ogiltiga värden.</response>
        /// <response code="404">Filmen finns inte.</response>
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

        /// <summary>
        /// Tar bort en film.
        /// </summary>
        /// <param name="id">Filmens id.</param>
        /// <response code="204">Filmen togs bort.</response>
        /// <response code="404">Filmen finns inte.</response>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMovie(int id)
        {
            await _services.Movies.DeleteMovieAsync(id);

            return NoContent();
        }
    }
}