using Microsoft.EntityFrameworkCore;
using MovieCore.DomainContracts;
using System;
using System.Collections.Generic;
using System.Text;
using MovieCore.Entities;

namespace MovieData.Repositories
{
    public class GenreRepository : IGenreRepository
    {
        private readonly MovieApiContext _context;

        public GenreRepository(MovieApiContext context)
        {
            _context = context;
        }

        public async Task<Genre?> GetAsync(int id)
        {
            return await _context.Genres.FirstOrDefaultAsync(g => g.Id == id);
        }
    }
}
