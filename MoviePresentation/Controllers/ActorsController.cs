using Microsoft.AspNetCore.Mvc;
using MovieContracts;
using MovieCore.DTOs;

namespace MoviePresentation.Controllers
{
    /// <summary>
    /// Hanterar skådespelare.
    /// </summary>
    [Route("api/actors")]
    [ApiController]
    public class ActorsController : ControllerBase
    {
        private readonly IServiceManager _services;

        public ActorsController(IServiceManager services)
        {
            _services = services;
        }

        /// <summary>
        /// Hämtar en sida med skådespelare.
        /// </summary>
        /// <param name="paging">Sida och sidstorlek (standard 10, max 100).</param>
        /// <response code="200">Skådespelarna hämtades.</response>
        [HttpGet]
        public async Task<ActionResult<PagedResult<ActorDto>>> GetActors([FromQuery] PagingParameters paging)
        {
            return Ok(await _services.Actors.GetActorsAsync(paging));
        }

        /// <summary>
        /// Hämtar en skådespelare.
        /// </summary>
        /// <param name="id">Skådespelarens id.</param>
        /// <response code="200">Skådespelaren hämtades.</response>
        /// <response code="404">Skådespelaren finns inte.</response>
        [HttpGet("{id}")]
        public async Task<ActionResult<ActorDto>> GetActor(int id)
        {
            return Ok(await _services.Actors.GetActorAsync(id));
        }

        /// <summary>
        /// Skapar en ny skådespelare.
        /// </summary>
        /// <param name="dto">Namn och födelseår.</param>
        /// <response code="201">Skådespelaren skapades.</response>
        /// <response code="400">Ogiltiga uppgifter.</response>
        [HttpPost]
        public async Task<ActionResult<ActorDto>> PostActor(ActorCreateDto dto)
        {
            var result = await _services.Actors.CreateActorAsync(dto);

            return CreatedAtAction(nameof(GetActor), new { id = result.Id }, result);
        }

        /// <summary>
        /// Uppdaterar en skådespelare.
        /// </summary>
        /// <param name="id">Skådespelarens id.</param>
        /// <param name="dto">De nya uppgifterna.</param>
        /// <response code="204">Skådespelaren uppdaterades.</response>
        /// <response code="400">Ogiltiga uppgifter.</response>
        /// <response code="404">Skådespelaren finns inte.</response>
        [HttpPut("{id}")]
        public async Task<IActionResult> PutActor(int id, ActorUpdateDto dto)
        {
            await _services.Actors.UpdateActorAsync(id, dto);

            return NoContent();
        }

        /// <summary>
        /// Kopplar en skådespelare till en film.
        /// </summary>
        /// <remarks>
        /// En skådespelare kan bara kopplas till samma film en gång.
        /// En dokumentär får max ha 10 skådespelare.
        /// </remarks>
        /// <param name="movieId">Filmens id.</param>
        /// <param name="actorId">Skådespelarens id.</param>
        /// <response code="204">Skådespelaren kopplades till filmen.</response>
        /// <response code="400">Dokumentären har redan 10 skådespelare.</response>
        /// <response code="404">Filmen eller skådespelaren finns inte.</response>
        /// <response code="409">Skådespelaren är redan kopplad till filmen.</response>
        [HttpPost("/api/movies/{movieId}/actors/{actorId}")]
        public async Task<IActionResult> AddActorToMovie(int movieId, int actorId)
        {
            await _services.Actors.AddActorToMovieAsync(movieId, actorId);

            return NoContent();
        }
    }
}