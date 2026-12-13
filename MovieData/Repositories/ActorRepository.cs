using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using MovieCore.DomainContracts;
using MovieCore.DTOs;
using MovieCore.Entities;

namespace MovieData.Repositories
{
    public class ActorRepository : IActorRepository
    {
        private readonly MovieApiContext _context;

        public ActorRepository(MovieApiContext context)
        {
            _context = context;
        }

        // Returns all actors in the database
        public async Task<IEnumerable<Actor>> GetAllAsync()
        {
            return await _context.Actors
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<(IEnumerable<Actor> Items, int TotalCount)> GetPagedAsync(PagingParameters parameters)
        {
            // Number of actors in the db - count
            var totalCount = await _context.Actors.CountAsync();

            // Sort, skip, take
            var items = await _context.Actors
                .AsNoTracking()
                .OrderBy(a => a.Id)
                .Skip((parameters.Page - 1) * parameters.PageSize)
                .Take(parameters.PageSize)
                .ToListAsync();

            return (items, totalCount);
        }

        // Looking for a specific actor based on Id. If found, the actor is returned
        public async Task<Actor?> GetAsync(int id)
        {
            return await _context.Actors.FirstOrDefaultAsync(a => a.Id == id);

            // Old version
            /*var actor = await _context.Actors.FirstOrDefaultAsync(
                a => a.Id == id);

            if (actor == null)
            {
                throw new KeyNotFoundException($"Actor med id {id} hittades inte");
            }

            return actor;*/
        }

        // Looking for an actor based on Id. If found, the method returns true
        public async Task<bool> AnyAsync(int id)
        {
            var actorExists = await _context.Actors.AnyAsync(a => a.Id == id);
            return actorExists;
        }

        public void Add(Actor actor)
        {
            _context.Actors.Add(actor);
        }

        public void Update(Actor actor)
        {
            _context.Actors.Update(actor);
        }

        public void Remove(Actor actor)
        {
            _context.Actors.Remove(actor);
        }
    }
}
