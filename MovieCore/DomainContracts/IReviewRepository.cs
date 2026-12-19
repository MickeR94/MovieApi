using MovieCore.DTOs;
using MovieCore.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MovieCore.DomainContracts
{
    public interface IReviewRepository
    {
        Task<IEnumerable<Review>> GetAllAsync();
        Task<(IEnumerable<Review> Items, int TotalCount)> GetByMovieIdAsync(int movieId, PagingParameters parameters);
        Task<Review?> GetAsync(int id);
        Task<bool> AnyAsync(int id);
        Task<int> CountForMovieAsync(int movieId);
        void Add(Review review);
        void Update(Review review);
        void Remove(Review review);
    }
}
