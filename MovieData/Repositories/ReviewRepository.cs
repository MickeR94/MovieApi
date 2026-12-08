using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using MovieCore.DomainContracts;
using MovieCore.Entities;

namespace MovieData.Repositories
{
    public class ReviewRepository : IReviewRepository
    {
        private readonly MovieApiContext _context;

        public ReviewRepository(MovieApiContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Review>> GetAllAsync()
        {
            return await _context.Reviews.AsNoTracking().ToListAsync();
        }

        public async Task<Review> GetAsync(int id)
        {
            var review = await _context.Reviews.FirstOrDefaultAsync(r => r.Id == id);

            if(review == null)
            {
                throw new KeyNotFoundException($"Review med id {id} hittades inte");
            }

            return review;
        }

        public async Task<bool> AnyAsync(int id)
        {
            var review = await _context.Reviews.AnyAsync(r => r.Id == id);          

            return review;
        }

        public async Task<IEnumerable<Review>> GetByMovieIdAsync(int movieId)
        {
            return await _context.Reviews
                .AsNoTracking()
                .Where(r => r.MovieId == movieId)
                .ToListAsync();
        }

        public void Add(Review review)
        {
            _context.Reviews.Add(review);
        }

        public void Update(Review review)
        {
            _context.Reviews.Update(review);
        }

        public void Remove(Review review)
        {
            _context.Reviews.Remove(review);
        }

    }
}
