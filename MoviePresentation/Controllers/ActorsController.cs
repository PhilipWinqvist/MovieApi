using Microsoft.AspNetCore.Mvc;
using MovieContracts;
using MovieCore.DTOs;

namespace MoviePresentation.Controllers
{
    [Route("api/actors")]
    [ApiController]
    public class ActorsController : ControllerBase
    {
        private readonly IServiceManager _services;

        public ActorsController(IServiceManager services)
        {
            _services = services;
        }

        // GET: api/actors?page=1&pageSize=10
        [HttpGet]
        public async Task<ActionResult<PagedResult<ActorDto>>> GetActors([FromQuery] PagingParameters paging)
        {
            return Ok(await _services.Actors.GetActorsAsync(paging));
        }

        // GET: api/actors/1
        [HttpGet("{id}")]
        public async Task<ActionResult<ActorDto>> GetActor(int id)
        {
            return Ok(await _services.Actors.GetActorAsync(id));
        }

        // POST: api/actors
        [HttpPost]
        public async Task<ActionResult<ActorDto>> PostActor(ActorCreateDto dto)
        {
            var result = await _services.Actors.CreateActorAsync(dto);

            return CreatedAtAction(nameof(GetActor), new { id = result.Id }, result);
        }

        // PUT: api/actors/1
        [HttpPut("{id}")]
        public async Task<IActionResult> PutActor(int id, ActorUpdateDto dto)
        {
            await _services.Actors.UpdateActorAsync(id, dto);

            return NoContent();
        }

        // POST: api/movies/1/actors/2
        [HttpPost("/api/movies/{movieId}/actors/{actorId}")]
        public async Task<IActionResult> AddActorToMovie(int movieId, int actorId)
        {
            await _services.Actors.AddActorToMovieAsync(movieId, actorId);

            return NoContent();
        }
    }
}