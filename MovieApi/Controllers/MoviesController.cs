using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieCore.Entities;
using MovieData;
using MovieCore.DTOs;
using MovieCore.DomainContracts;

[Route("api/[controller]")]
[ApiController]
public class MoviesController : ControllerBase
{
    private readonly IUnitOfWork _context;
    public MoviesController(IUnitOfWork context)
    {
        _context = context;
    }

    // GET: api/Movies
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Movie>>> GetMovie()
    {
        var movies = await _context.Movies.GetAllAsync();
        return Ok(movies);

        /*var movies = await _context.Movies
        .Include(m => m.MovieDetails)
        .Include(m => m.Reviews)
        .Include(m => m.Actors)
        .ToListAsync();

        return Ok(movies);*/
    }

    // GET: api/Movies/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Movie>> GetMovie(int id)
    {
        var movie = await _context.Movies.GetAsync(id);

        if (movie == null)
        {
            return NotFound();
        }

        return movie;
    }

    // GET /api/movies/{id}/details
    /*[HttpGet("{id}/details")]
    public async Task<ActionResult<MovieDetails>> GetMovieDetails(int id)
    {
        var movie = await _context.MovieDetails.FindAsync(id);

        if(movie == null)
        {
            return NotFound();
        }

        return movie;
    }*/

    // GET api/Movies/{id}/details
    [HttpGet("{id}/details")]
    public async Task<ActionResult<MovieDetailsDto>> GetMovieDetails(int id)
    {
        var movie = await _context.Movies.GetWithDetailsAsync(id); // The new method GetWithDetailsAsync
        
        if(movie == null)
        {
            return NotFound();
        }

        var dto = new MovieDetailsDto
        {
            Movie = new MovieDto
            {
                Title = movie.Title,
                Year = movie.Year,
                Genre = movie.Genre,
                Duration = movie.Duration
            },
            MovieStats = new MovieStatsDto
            {
                Synopsis = movie.MovieDetails?.Synopsis ?? string.Empty,
                Language = movie.MovieDetails?.Language ?? string.Empty,
                Budget = movie.MovieDetails?.Budget ?? 0m
            },
            Reviews = movie.Reviews
            .Select(r => new ReviewDto
            {
                ReviewerName = r.ReviewerName,
                Comment = r.Comment,
                Rating = r.Rating
            }).ToList(),
            Actors = movie.Actors
                .Select(a => new ActorDto
                {
                    Id = a.Id,
                    Name = a.Name,
                    BirthYear = a.BirthYear
                }).ToList()
        };

        return Ok(dto);
        
        // Old version, pre implementation of IUnitOfWork
        /*
        var movieDetailsDto = await _context.Movies
            .Where(m => m.Id == id)
            .Select(m => new MovieDetailsDto
            {
                Movie = new MovieDto
                {
                    Title = m.Title,
                    Year = m.Year,
                    Genre = m.Genre,
                    Duration = m.Duration
                },
                MovieStats = new MovieStatsDto
                {
                    Synopsis = m.MovieDetails != null ? m.MovieDetails.Synopsis : string.Empty,
                    Language = m.MovieDetails != null ? m.MovieDetails.Language : string.Empty,
                    Budget = m.MovieDetails != null ? m.MovieDetails.Budget : 0m
                },
                Reviews = m.Reviews
                    .Select(r => new ReviewDto
                    {
                        ReviewerName = r.ReviewerName,
                        Comment = r.Comment,
                        Rating = r.Rating
                    })
                    .ToList(),
                Actors = m.Actors
                    .Select(a => new ActorDto
                    {
                        Id = a.Id,
                        Name = a.Name,
                        BirthYear = a.BirthYear
                    })
                    .ToList()
            })
            .FirstOrDefaultAsync();

        if (movieDetailsDto == null)
        {
            return NotFound();
        }

        return Ok(movieDetailsDto);
        */
    }

    // PUT: api/Movies/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutMovie(int id, Movie movie)
    {
        if (id != movie.Id)
        {
            return BadRequest();
        }

        if(!await _context.Movies.AnyAsync(id))
        {
            return NotFound();
        }

        _context.Movies.Update(movie);
        await _context.CompleteAsync();

        return NoContent();

            /* OLD verion
            _context.Entry(movie).State = EntityState.Modified;

            try
            {
                await _context.CompleteAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MovieExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }*/


    }

    // POST: api/Movies
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<Movie>> PostMovie(Movie movie)
    {
        _context.Movies.Add(movie);
        await _context.CompleteAsync();

        return CreatedAtAction(nameof(GetMovie), new { id = movie.Id }, movie);
    }

    // DELETE: api/Movies/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMovie(int id)
    {
        var movie = await _context.Movies.GetAsync(id);
        if (movie == null)
        {
            return NotFound();
        }

        _context.Movies.Remove(movie);
        await _context.CompleteAsync();

        return NoContent();
    }

    // No longer needed because AnyAsync has taken its place
    /*private bool MovieExists(int? id)
    {
        return _context.Movies.Any(e => e.Id == id);
    }*/
}
