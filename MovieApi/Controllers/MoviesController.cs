using Azure;
using Microsoft.AspNetCore.Mvc;
using Movie.Service.Contracts;
using MovieCore.DTOs;
using Microsoft.AspNetCore.JsonPatch.SystemTextJson;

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
        await _serviceManager.MovieService.DeleteAsync(id);       

        return NoContent();
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateMovie(int id, MovieUpdateDto updateDto)
    {
        await _serviceManager.MovieService.UpdateAsync(id, updateDto);        

        return NoContent();
    }

    // PATCH api/movies/5
    [HttpPatch("{id}")]
    public async Task<IActionResult> PatchMovie(int id, JsonPatchDocument<MoviePatchDto> patchDocument)
    {
        var dto = await _serviceManager.MovieService.GetMovieForPatchAsync(id);

        patchDocument.ApplyTo(dto, error => ModelState.AddModelError(error.AffectedObject?.GetType().Name ?? "patch", error.ErrorMessage));

        if(!ModelState.IsValid || !TryValidateModel(dto))
        {
            return ValidationProblem(ModelState);
        }

        await _serviceManager.MovieService.PatchMovieAsync(id, dto);
        return NoContent();
    }
}
