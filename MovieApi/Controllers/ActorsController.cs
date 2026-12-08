using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieCore.DomainContracts;
using MovieCore.Entities;

[Route("api/[controller]")]
[ApiController]
public class ActorsController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;

    public ActorsController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    // GET api/Actors
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Actor>>> GetActor()
    {
        return Ok(await _unitOfWork.Actors.GetAllAsync());
    }

    // Get /api/Actors/3
    [HttpGet("{id}")]
    public async Task<ActionResult<Actor>> GetActor(int id)
    {
        var actor = await _unitOfWork.Actors.GetAsync(id);

        if (actor == null)
        {
            return NotFound();
        }

        return actor;
    }

    // PUT /api/actors/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> PutActor(int id, Actor actor)
    {
        if (id != actor.Id)
        {
            return BadRequest();
        }

        _unitOfWork.Actors.Update(actor);

        try
        {
            await _unitOfWork.CompleteAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _unitOfWork.Actors.AnyAsync(id))
            {
                return NotFound();
            }

            throw;
        }

        return NoContent();
    }

    // POST: api/actors
    [HttpPost]
    public async Task<ActionResult<Actor>> PostActor(Actor actor)
    {
        _unitOfWork.Actors.Add(actor);
        await _unitOfWork.CompleteAsync();

        return CreatedAtAction(nameof(GetActor), new { id = actor.Id }, actor);
    }

    // POST: api/movies/{movieId}/actors/{actorId}
    [HttpPost("/api/movies/{movieId}/actors/{actorId}")]
    public async Task<ActionResult<Actor>> PostMovieActor(int movieId, int actorId)
    {
        var movie = await _unitOfWork.Movies.GetWithActorsAsync(movieId);
        if (movie == null)
        {
            return NotFound($"Filmen med id {movieId} hittades ej");
        }

        var actor = await _unitOfWork.Actors.GetAsync(actorId);
        if (actor == null)
        {
            return NotFound($"Skådespelaren med id {actorId} hittades ej");
        }

        if (!movie.Actors.Contains(actor))
        {
            movie.Actors.Add(actor);
            await _unitOfWork.CompleteAsync();
        }

        return Ok(actor);
    }
}

