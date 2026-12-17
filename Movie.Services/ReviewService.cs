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
        public async Task<PagedResult<ReviewDto>> GetByMovieIdAsync(int movieId, PagingParameters pagingParameters, CancellationToken cancellationToken = default)
        {
            var (items, totalCount) = await _unitOfWork.Reviews.GetByMovieIdAsync(movieId, pagingParameters);

            var dtos = items.Select(r => new ReviewDto
            {
                Id = r.Id,
                MovieId = r.MovieId,
                ReviewerName = r.ReviewerName,
                Comment = r.Comment,
                Rating = r.Rating
            }).ToList();

            return new PagedResult<ReviewDto>
            {
                Data = dtos,
                Meta = new PagingMetadata
                {
                    TotalItems = totalCount,
                    CurrentPage = pagingParameters.Page,
                    TotalPages = (int)Math.Ceiling(totalCount / (double)pagingParameters.PageSize),
                    PageSize = pagingParameters.PageSize
                }
            };
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var review = await _unitOfWork.Reviews.GetAsync(id);
            if(review == null)
            {
                return false;
            }

            _unitOfWork.Reviews.Remove(review);
            await _unitOfWork.CompleteAsync();

            return true;
        }

        public async Task<ReviewDto?> CreateAsync(int movieId, ReviewCreateDto createDto, CancellationToken cancellationToken = default)
        {
            // Find the movie that should be reviewed            
            if(!await _unitOfWork.Movies.AnyAsync(movieId))
            {
                return null; 
            }

            var review = new MovieCore.Entities.Review
            {                
                MovieId = movieId,
                ReviewerName = createDto.ReviewerName,
                Comment = createDto.Comment,
                Rating = createDto.Rating
            };

            _unitOfWork.Reviews.Add(review);
            await _unitOfWork.CompleteAsync();

            return new ReviewDto 
            {   
                Id = review.Id,
                MovieId = review.MovieId,
                ReviewerName = review.ReviewerName, 
                Comment = review.Comment, 
                Rating = review.Rating 
            };
        }
    }
}
