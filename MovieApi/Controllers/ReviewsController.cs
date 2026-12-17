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
        public async Task<ActionResult<IEnumerable<ReviewDto>>> GetMovieReviews(int movieId, [FromQuery] PagingParameters pagingParameters)
        {
            var result = await _serviceManager.ReviewService.GetByMovieIdAsync(movieId, pagingParameters);
            return Ok(result);
        }

        // POST: /api/movies/{movieId}/reviews
        [HttpPost("/api/movies/{movieId}/reviews")]
        public async Task<ActionResult<ReviewDto>> PostReview(int movieId, ReviewCreateDto reviewCreateDto)
        {
            var created = await _serviceManager.ReviewService.CreateAsync(movieId, reviewCreateDto);
            
            if(created == null)
            {
                return NotFound();
            }                        
            
            return CreatedAtAction(nameof(GetMovieReviews), new {movieId}, created);
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteReview(int id)
        {
            var deleted = await _serviceManager.ReviewService.DeleteAsync(id);
            if(!deleted)
            {
                return NotFound();
            }

            return NoContent();
        }

    }
}
