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

    // POST: api/Movies
    [HttpPost]
    public async Task<ActionResult<MovieDto>> PostMovie(MovieCreateDto createDto)
    {
        var created = await _serviceManager.MovieService.CreateAsync(createDto);
        return CreatedAtAction(nameof(GetMovieDetails), new { id = created.Id }, created);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMovie(int id)
    {
        var deleted = await _serviceManager.MovieService.DeleteAsync(id);

        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateMovie(int id, MovieUpdateDto updateDto)
    {
        var updated = await _serviceManager.MovieService.UpdateAsync(id, updateDto);
        if (!updated)
        {
            return NotFound();
        }

        return NoContent();
    }

}
