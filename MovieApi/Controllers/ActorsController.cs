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
}