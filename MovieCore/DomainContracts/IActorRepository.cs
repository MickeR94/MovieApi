using System;
using System.Collections.Generic;
using System.Text;
using MovieCore.DTOs;
using MovieCore.Entities;

namespace MovieCore.DomainContracts
{
    public interface IActorRepository
    {
        Task<IEnumerable<Actor>> GetAllAsync();
        Task<(IEnumerable<Actor> Items, int TotalCount)> GetPagedAsync(PagingParameters pagingParameters);
        Task<Actor?> GetAsync(int id);
        Task<bool> AnyAsync(int id);
        void Add(Actor actor);
        void Update(Actor actor);
        void Remove(Actor actor);        
    }
}