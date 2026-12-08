using MovieCore.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MovieCore.DomainContracts
{
    public interface IReviewRepository
    {
        Task<IEnumerable<Review>> GetAllAsync();
        Task<IEnumerable<Review>> GetByMovieIdAsync(int movieId);
        Task<Review?> GetAsync(int id);
        Task<bool> AnyAsync(int id);
        void Add(Review review);
        void Update(Review review);
        void Remove(Review review);
    }
}
