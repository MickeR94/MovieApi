using Microsoft.AspNetCore.Mvc;
using Movie.Service.Contracts;
using MovieCore.DTOs;

[Route("api/[controller]")]
[ApiController]
public class ActorsController : ControllerBase
{
    private readonly IServiceManager _serviceManager;

    public ActorsController(IServiceManager serviceManager)
    {
        _serviceManager = serviceManager;
    }

    // GET api/Actors?page=1&pageSize=10
    [HttpGet]
    public async Task<ActionResult<PagedResult<ActorDto>>> GetActors([FromQuery] PagingParameters pagingParameters)
    {
        var result = await _serviceManager.ActorService.GetPagedAsync(pagingParameters);
        return Ok(result);
    }

    // GET api/Actors/3
    [HttpGet("{id}")]
    public async Task<ActionResult<ActorDto>> GetActor(int id)
    {
        var actor = await _serviceManager.ActorService.GetByIdAsync(id);

        if (actor == null)
        {
            return NotFound();
        }

        return Ok(actor);
    }

    // DELETE api/Actors/{id}
    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteActor(int id)
    {
        var deleted = await _serviceManager.ActorService.DeleteAsync(id);
        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }

    //POST api/Actors
    [HttpPost]
    public async Task<ActionResult<ActorDto>> CreateActor(ActorCreateDto createDto)
    {
        var created = await _serviceManager.ActorService.CreateAsync(createDto);
        return CreatedAtAction(nameof(GetActor), new { id = created.Id }, created);
    }

    // PUT api/Actors/id
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateActor(int id, ActorUpdateDto updateDto)
    {
        var updated = await _serviceManager.ActorService.UpdateAsync(id, updateDto);
        if (!updated)
        {
            return NotFound();
        }

        return NoContent();
    }

    // POST: api/movies/{movieId}/actors/{actorId}
    [HttpPost("/api/movies/{movieId}/actors/{actorId}")]
    public async Task<ActionResult<ActorDto>> AddActorToMovie(int movieId, int actorId)
    {
        var actor = await _serviceManager.ActorService.AddToMovieAsync(movieId, actorId);

        if (actor == null)
        {
            return NotFound();
        }

        return Ok(actor);
    }
}