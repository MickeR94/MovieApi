using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using MovieCore.Entities;
using MovieData;
namespace MovieApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReviewsController : ControllerBase
    {
        private readonly MovieApiContext _context;

        public ReviewsController(MovieApiContext context)
        {
            _context = context;
        }

        // GET /api/movies/{movieId}/reviews <-- should get a collection of reviews, a list
        [HttpGet("/api/movies/{movieId}/reviews")]
        public async Task<ActionResult<IEnumerable<Review>>> GetMovieReviews(int movieId)
        {
            //var reviews = await _context.Reviews.FindAsync(movieId);
            var reviews = await _context.Reviews.Where(r => r.MovieId == movieId).ToListAsync();

            return Ok(reviews);
        }


        // POST /api/movies/{movieId}/reviews <-- Post a review to a specific movie, key is movieId
        [HttpPost("/api/movies/{movieId}/reviews")]
        public async Task<ActionResult<Review>> PostMovieReview(int movieId, Review review) // two parameters: the movieId and the review object, which contains ReviewerName, potential comment, and a rating
        {
            var movie = await _context.Movies.FirstOrDefaultAsync(m => m.Id == movieId);
            if(movie == null)
            {
                return NotFound();
            }

            review.MovieId = movieId;
            _context.Reviews.Add(review);

            await _context.SaveChangesAsync();
            return Created("", review);
        }

        // DELETE /api/reviews/{id}
        [HttpDelete("{id}")] // delete a specific review based on its id
        public async Task<IActionResult> DeleteReview(int id)
        {
            var review = await _context.Reviews.FindAsync(id);
            if(review == null)
            {
                return NotFound();
            }

            _context.Reviews.Remove(review);
            await _context.SaveChangesAsync();

            return NoContent();
        }

    }
}
