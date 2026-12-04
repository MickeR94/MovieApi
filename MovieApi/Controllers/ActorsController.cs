using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieData;
using MovieCore.Entities;

[Route("api/[controller]")]
[ApiController]
public class ActorsController : ControllerBase
{
    private readonly MovieApiContext _context;

    public ActorsController(MovieApiContext context)
    {
        _context = context;
    }

    // GET api/Actors
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Actor>>> GetActor()
    {
        return await _context.Actors.ToListAsync();
        /*var actors = await _context.Actors
        .ToListAsync();

        return Ok(actors);*/
    }


    // Get /api/Actors/3
    [HttpGet("{id}")]
    public async Task<ActionResult<Actor>> GetActor(int id)
    {
        var actor = await _context.Actors.FindAsync(id);

        if(actor == null)
        {
            return NotFound();
        }

        return actor;
    }


    // PUT /api/actors/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> PutActor(int? id, Actor actor)
    {
        if(id != actor.Id)
        {
            return BadRequest();
        }

        _context.Entry(actor).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!ActorExists(id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return NoContent();
    }

    // POST: api/actors
    [HttpPost("/api/actors")]
    public async Task<ActionResult<Actor>> PostActor(Actor actor)
    {
        _context.Actors.Add(actor);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetActor", new { id = actor.Id }, actor);
    }


    // POST: api/movies/{movieId}/actors/{actorId}
    [HttpPost("/api/movies/{movieId}/actors/{actorId}")]
    public async Task<ActionResult<Actor>> PostMovieActor(int movieId, int actorId)
    {
        var movie = await _context.Movies.Include(m => m.Actors).FirstOrDefaultAsync(m => m.Id == movieId);
        var actor = await _context.Actors.FirstOrDefaultAsync(a => a.Id == actorId);

        if(movie == null)
        {
            return NotFound($"Filmen med id {movieId} hittades ej");
        }
        if(actor == null)
        {
            return NotFound($"Skådespelaren med id {actorId} hittades ej");
        }

        if (!movie.Actors.Contains(actor))
        {
            movie.Actors.Add(actor);
        }

        await _context.SaveChangesAsync();
        return Ok(actor);
    
    }

    private bool ActorExists(int? id)
    {
        return _context.Actors.Any(e => e.Id == id);
    }

}

