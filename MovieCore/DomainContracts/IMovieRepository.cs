using System;
using System.Collections.Generic;
using System.Text;
using MovieCore.DTOs;
using MovieCore.Entities;

namespace MovieCore.DomainContracts
{
    public interface IMovieRepository
    {
        Task<IEnumerable<Movie>> GetAllAsync();
        Task<(IEnumerable<Movie> Items, int TotalCount)> GetPagedAsync(PagingParameters parameters);
        Task<Movie?> GetAsync(int id);
        Task<Movie?> GetWithDetailsAsync(int id);  
        Task<Movie?> GetWithActorsAsync(int id);
        Task<Movie?> GetForPatchAsync(int id);
        Task<bool> TitleExistsAsync(string title, int? exceptMovieId = null);
        Task<bool> AnyAsync(int id);
        void Add(Movie movie);
        void Update(Movie movie);
        void Remove(Movie movie);

    }
}
