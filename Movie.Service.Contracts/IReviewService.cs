using MovieCore.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Movie.Service.Contracts
{
    public interface IReviewService
    {
        Task<IEnumerable<ReviewDto>> GetByMovieIdAsync(int movieId, CancellationToken cancellationToken = default);
    }
}
