using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using MovieCore.DomainContracts;
using MovieCore.Entities;

namespace MovieData.Repositories
{
    public class MovieRepository : IMovieRepository
    {
        private readonly MovieApiContext _context;
        public MovieRepository(MovieApiContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Movie>> GetAllAsync()
        {
            return await _context.Movies
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Movie> GetAsync(int id)
        {
            var movie = await _context.Movies.FirstOrDefaultAsync(
                m => m.Id == id);

            if(movie == null)
            {
                throw new KeyNotFoundException($"Movie med id {id} hittades inte");
            }

            return movie;
        }

        public async Task<bool> AnyAsync(int id)
        {            
            var movieExists = await _context.Movies.AnyAsync(m => m.Id == id);
            return movieExists;
        }

        public void Add(Movie movie)
        {
            _context.Movies.Add(movie);
        }

        public void Update(Movie movie)
        {
            _context.Movies.Update(movie);
        }

        public void Remove(Movie movie)
        {
            _context.Movies.Remove(movie);
        }
    }
}
