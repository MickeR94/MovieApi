using Movie.Service.Contracts;
using MovieCore.DomainContracts;
using MovieCore.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Movie.Services
{
    public class ReviewService : IReviewService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ReviewService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // Get the reviews to a given movie
        public async Task<IEnumerable<ReviewDto>> GetByMovieIdAsync(int movieId, CancellationToken cancellationToken = default)
        {
            var reviews = await _unitOfWork.Reviews.GetByMovieIdAsync(movieId);
            
            var reviewDtos = reviews.Select(r => new ReviewDto
            {
                ReviewerName = r.ReviewerName,
                Comment = r.Comment,
                Rating = r.Rating
            }).ToList();

            return reviewDtos;
        }
    }
}
