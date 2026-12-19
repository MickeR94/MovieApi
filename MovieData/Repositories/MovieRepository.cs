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
                .Include(m => m.Genre)
                .ToListAsync();
        }

        public async Task<(IEnumerable<Movie> Items, int TotalCount)> GetPagedAsync(PagingParameters parameters)
        {
            // Counting all movies in the DB
            var totalCount = await _context.Movies.CountAsync();

            var items = await _context.Movies
                .AsNoTracking()
                .Include(m => m.Genre)
                .OrderBy(m => m.Id) //Or by title could be cool. If that's the case, add .ThenBy for Id so movies with same names are always in same order
                .Skip((parameters.Page - 1) * parameters.PageSize)
                .Take(parameters.PageSize)
                .ToListAsync();

            return (items, totalCount);
        }

        public async Task<Movie?> GetAsync(int id)
        {
            return await _context.Movies.FirstOrDefaultAsync(m => m.Id == id);

            
        }

        // Updated from part 3 task 1. Corresponding changes have been made in IMovieRepository. Method called in MoviesController
        public async Task<Movie?> GetWithDetailsAsync(int id)
        {
            return await _context.Movies
                .AsNoTracking()
                .Include(m => m.MovieDetails)
                .Include(m => m.Reviews)
                .Include(m => m.Actors)
                .Include(m => m.Genre)
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task<Movie?> GetWithActorsAsync(int id)
        {
            return await _context.Movies
                .Include(m => m.Actors)
                .Include(m => m.Genre)
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task<Movie?> GetForPatchAsync(int id)
        {
            return await _context.Movies
                .Include(m => m.MovieDetails)
                .Include(m => m.Actors) // for the documentary rule --> max 10 actors
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task<bool> TitleExistsAsync(string title, int? exceptMovieId = null)
        {
            return await _context.Movies.AnyAsync(m => 
                m.Title == title && (exceptMovieId == null || m.Id != exceptMovieId));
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
