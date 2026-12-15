using Microsoft.AspNetCore.Mvc;
using MovieCore.DomainContracts;
using MovieCore.DTOs;
using MovieCore.Models;

[Route("api/actors")]
[ApiController]
public class ActorsController : ControllerBase
{
    private readonly IUnitOfWork _uow;
    public ActorsController(IUnitOfWork uow)
    {
        _uow = uow;
    }

    // GET: api/actors?page=1&pageSize=10
    [HttpGet]
    public async Task<ActionResult<PagedResult<ActorDto>>> GetActors([FromQuery] PagingParameters paging)
    {
        var (actors, totalItems) = await _uow.Actors.GetAllAsync(paging.Page, paging.PageSize);

        var data = actors.Select(a => new ActorDto
        {
            Id = a.Id,
            Name = a.Name,
            BirthYear = a.BirthYear
        }).ToList();

        return Ok(PagedResult<ActorDto>.Create(data, totalItems, paging.Page, paging.PageSize));
    }

    // GET: api/actors/1
    [HttpGet("{id}")]
    public async Task<ActionResult<ActorDto>> GetActor(int id)
    {
        var actor = await _uow.Actors.GetAsync(id);

        if (actor == null)
        {
            return NotFound();
        }

        return Ok(new ActorDto
        {
            Id = actor.Id,
            Name = actor.Name,
            BirthYear = actor.BirthYear
        });
    }

    // POST: api/actors
    [HttpPost]
    public async Task<ActionResult<ActorDto>> PostActor(ActorCreateDto dto)
    {
        var actor = new Actor
        {
            Name = dto.Name,
            BirthYear = dto.BirthYear
        };

        _uow.Actors.Add(actor);
        await _uow.CompleteAsync();

        var result = new ActorDto
        {
            Id = actor.Id,
            Name = actor.Name,
            BirthYear = actor.BirthYear
        };

        return CreatedAtAction("GetActor", new { id = actor.Id }, result);
    }

    // PUT: api/actors/1
    [HttpPut("{id}")]
    public async Task<IActionResult> PutActor(int id, ActorUpdateDto dto)
    {
        var actor = await _uow.Actors.GetAsync(id);

        if (actor == null)
        {
            return NotFound();
        }

        actor.Name = dto.Name;
        actor.BirthYear = dto.BirthYear;

        await _uow.CompleteAsync();

        return NoContent();
    }

    // POST: api/movies/1/actors/2
    [HttpPost("/api/movies/{movieId}/actors/{actorId}")]
    public async Task<IActionResult> AddActorToMovie(int movieId, int actorId)
    {
        var movie = await _uow.Movies.GetAsync(movieId, includeAll: true);

        if (movie == null)
        {
            return NotFound();
        }

        var actor = await _uow.Actors.GetAsync(actorId);

        if (actor == null)
        {
            return NotFound();
        }

        if (movie.Actors.Any(a => a.Id == actorId))
        {
            return Conflict("Skådespelaren är redan kopplad till filmen.");
        }

        movie.Actors.Add(actor);
        await _uow.CompleteAsync();

        return NoContent();
    }
}