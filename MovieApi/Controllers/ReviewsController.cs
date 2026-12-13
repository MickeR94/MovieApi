using Microsoft.AspNetCore.Mvc;
using Movie.Service.Contracts;
using MovieCore.DTOs;

namespace MovieApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReviewsController : ControllerBase
    {
        private readonly IServiceManager _serviceManager;

        public ReviewsController(IServiceManager serviceManager)
        {
            _serviceManager = serviceManager;
        }

        // GET /api/movies/{movieId}/reviews <-- should get a collection of reviews, a list
        [HttpGet("/api/movies/{movieId}/reviews")]
        public async Task<ActionResult<IEnumerable<ReviewDto>>> GetMovieReviews(int movieId)
        {
            var reviews = await _serviceManager.ReviewService.GetByMovieIdAsync(movieId);
            //var reviews = await _context.Reviews.FindAsync(movieId);
            //var reviews = await _context.Reviews.Where(r => r.MovieId == movieId).ToListAsync();

            return Ok(reviews);
        }

        
        // POST /api/movies/{movieId}/reviews <-- Post a review to a specific movie, key is movieId
        /*
        [HttpPost("/api/movies/{movieId}/reviews")]
        public async Task<ActionResult<Review>> PostMovieReview(int movieId, Review review) // two parameters: the movieId and the review object, which contains ReviewerName, potential comment, and a rating
        {
            if(!await _serviceManager.MovieService.AnyAsync(movieId))
            {
                return NotFound();
            }

            review.MovieId = movieId;
            _serviceManager.ReviewService.Add(review);

            await _serviceManager.CompleteAsync();
            return Created("", review);
        }*/

        /*
        // DELETE /api/reviews/{id}
        [HttpDelete("{id}")] // delete a specific review based on its id
        public async Task<IActionResult> DeleteReview(int id)
        {
            var review = await _serviceManager.Reviews.GetAsync(id); // FindAsync was previosuly used. Works for EF Core
            if(review == null)
            {
                return NotFound();
            }

            _serviceManager.Reviews.Remove(review);
            await _serviceManager.CompleteAsync();

            return NoContent();
        }*/

    }
}
