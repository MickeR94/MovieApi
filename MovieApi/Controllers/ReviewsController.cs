using Microsoft.AspNetCore.Mvc;
using MovieCore.Entities;
using MovieCore.DomainContracts;

namespace MovieApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReviewsController : ControllerBase
    {
        private readonly IUnitOfWork _context;

        public ReviewsController(IUnitOfWork context)
        {
            _context = context;
        }

        // GET /api/movies/{movieId}/reviews <-- should get a collection of reviews, a list
        [HttpGet("/api/movies/{movieId}/reviews")]
        public async Task<ActionResult<IEnumerable<Review>>> GetMovieReviews(int movieId)
        {
            var reviews = await _context.Reviews.GetByMovieIdAsync(movieId);
            //var reviews = await _context.Reviews.FindAsync(movieId);
            //var reviews = await _context.Reviews.Where(r => r.MovieId == movieId).ToListAsync();

            return Ok(reviews);
        }


        // POST /api/movies/{movieId}/reviews <-- Post a review to a specific movie, key is movieId
        [HttpPost("/api/movies/{movieId}/reviews")]
        public async Task<ActionResult<Review>> PostMovieReview(int movieId, Review review) // two parameters: the movieId and the review object, which contains ReviewerName, potential comment, and a rating
        {
            if(!await _context.Movies.AnyAsync(movieId))
            {
                return NotFound();
            }
            
            // Older version of the same thing as above. New verison is more streamlined
            /*var movie = await _context.Movies.FirstOrDefaultAsync(m => m.Id == movieId);
            if(movie == null)
            {
                return NotFound();
            }*/

            review.MovieId = movieId;
            _context.Reviews.Add(review);

            await _context.CompleteAsync();
            return Created("", review);
        }

        // DELETE /api/reviews/{id}
        [HttpDelete("{id}")] // delete a specific review based on its id
        public async Task<IActionResult> DeleteReview(int id)
        {
            var review = await _context.Reviews.GetAsync(id); // FindAsync was previosuly used. Works for EF Core
            if(review == null)
            {
                return NotFound();
            }

            _context.Reviews.Remove(review);
            await _context.CompleteAsync();

            return NoContent();
        }

    }
}
