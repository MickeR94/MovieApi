using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using MovieCore.DomainContracts;
using MovieCore.DTOs;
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

        public async Task<(IEnumerable<Movie> Items, int TotalCount)> GetPagedAsync(PagingParameters parameters)
        {
            // Counting all movies in the DB
            var totalCount = await _context.Movies.CountAsync();

            var items = await _context.Movies
                .AsNoTracking()
                .OrderBy(m => m.Id) //Or by title could be cool. If that's the case, add .ThenBy for Id so movies with same names are always in same order
                .Skip((parameters.Page - 1) * parameters.PageSize)
                .Take(parameters.PageSize)
                .ToListAsync();

            return (items, totalCount);
        }

        public async Task<Movie?> GetAsync(int id)
        {
            return await _context.Movies.FirstOrDefaultAsync(m => m.Id == id);

            // Old version
            /*
            var movie = await _context.Movies.FirstOrDefaultAsync(
                m => m.Id == id);

            if(movie == null)
            {
                throw new KeyNotFoundException($"Movie med id {id} hittades inte");
            }

            return movie;*/
        }

        // Updated from part 3 task 1. Corresponding changes have been made in IMovieRepository. Method called in MoviesController
        public async Task<Movie?> GetWithDetailsAsync(int id)
        {
            return await _context.Movies
                .AsNoTracking()
                .Include(m => m.MovieDetails)
                .Include(m => m.Reviews)
                .Include(m => m.Actors)
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task<Movie?> GetWithActorsAsync(int id)
        {
            return await _context.Movies
                .Include(m => m.Actors)
                .FirstOrDefaultAsync(m => m.Id == id);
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
