using Microsoft.EntityFrameworkCore;
using MovieCore.DomainContracts;
using MovieCore.DTOs;
using MovieCore.Entities;
using System;
using System.Collections.Generic;
using System.Text;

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

        public async Task<Review?> GetAsync(int id)
        {
            return await _context.Reviews.FirstOrDefaultAsync(r => r.Id == id);            
        }

        public async Task<bool> AnyAsync(int id)
        {
            var review = await _context.Reviews.AnyAsync(r => r.Id == id);          

            return review;
        }

        public async Task<(IEnumerable<Review> Items, int TotalCount)> GetByMovieIdAsync(int movieId, PagingParameters parameters)
        {
            var query = _context.Reviews
                .AsNoTracking()
                .Where(r => r.MovieId == movieId);

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderBy(r => r.Id)
                .Skip((parameters.Page - 1) * parameters.PageSize)
                .Take(parameters.PageSize)
                .ToListAsync();

            return (items, totalCount);
        }
        public async Task<int> CountForMovieAsync(int movieId)
        {
            return await _context.Reviews.CountAsync(r => r.MovieId == movieId);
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
