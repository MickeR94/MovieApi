using MovieCore.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Movie.Service.Contracts
{
    public interface IReviewService
    {
        Task<PagedResult<ReviewDto>> GetByMovieIdAsync(int movieId, PagingParameters pagingParameters, CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
        Task<ReviewDto?> CreateAsync(int movieId, ReviewCreateDto createDto, CancellationToken cancellationToken = default);
    }
}
 