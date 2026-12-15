using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieCore.DTOs;
using MovieCore.Models;
using MovieData;

[Route("api/actors")]
[ApiController]
public class ActorsController : ControllerBase
{
    private readonly MovieContext _context;
    public ActorsController(MovieContext context)
    {
        _context = context;
    }

    // GET: api/actors
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ActorDto>>> GetActors()
    {
        var actors = await _context.Actor
            .Select(a => new ActorDto
            {
                Id = a.Id,
                Name = a.Name,
                BirthYear = a.BirthYear
            })
            .ToListAsync();

        return Ok(actors);
    }

    // GET: api/actors/1
    [HttpGet("{id}")]
    public async Task<ActionResult<ActorDto>> GetActor(int id)
    {
        var actor = await _context.Actor
            .Where(a => a.Id == id)
            .Select(a => new ActorDto
            {
                Id = a.Id,
                Name = a.Name,
                BirthYear = a.BirthYear
            })
            .FirstOrDefaultAsync();

        if (actor == null)
        {
            return NotFound();
        }

        return Ok(actor);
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

        _context.Actor.Add(actor);
        await _context.SaveChangesAsync();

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
        var actor = await _context.Actor.FindAsync(id);

        if (actor == null)
        {
            return NotFound();
        }

        actor.Name = dto.Name;
        actor.BirthYear = dto.BirthYear;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // POST: api/movies/1/actors/2  (lägg till en skådespelare till en film)
    [HttpPost("/api/movies/{movieId}/actors/{actorId}")]
    public async Task<IActionResult> AddActorToMovie(int movieId, int actorId)
    {
        var movie = await _context.Movie
            .Include(m => m.Actors)
            .FirstOrDefaultAsync(m => m.Id == movieId);

        if (movie == null)
        {
            return NotFound();
        }

        var actor = await _context.Actor.FindAsync(actorId);

        if (actor == null)
        {
            return NotFound();
        }

        if (movie.Actors.Any(a => a.Id == actorId))
        {
            return Conflict("Skådespelaren är redan kopplad till filmen.");
        }

        movie.Actors.Add(actor);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}