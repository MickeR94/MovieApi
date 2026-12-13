using Microsoft.AspNetCore.Mvc;
using Movie.Service.Contracts;
using MovieCore.DTOs;

[Route("api/[controller]")]
[ApiController]
public class MoviesController : ControllerBase
{
    private readonly IServiceManager _serviceManager;
    public MoviesController(IServiceManager serviceManager)
    {
        _serviceManager = serviceManager;
    }

    // GET: api/Movies
    [HttpGet]
    public async Task<ActionResult<PagedResult<MovieDto>>> GetMovies([FromQuery] PagingParameters pagingParameters)
    {
        var result = await _serviceManager.MovieService.GetPagedAsync(pagingParameters);
        return Ok(result);
    }

    // GET: api/Movies/5/details
    [HttpGet("{id}/details")]
    public async Task<ActionResult<MovieDetailsDto>> GetMovieDetails(int id)
    {
        var dto = await _serviceManager.MovieService.GetByIdAsync(id);

        if (dto == null)
        {
            return NotFound();
        }

        return Ok(dto);
    }
}
