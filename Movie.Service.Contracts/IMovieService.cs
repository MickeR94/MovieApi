using System;
using System.Collections.Generic;
using System.Text;
using MovieCore.DTOs;

namespace Movie.Service.Contracts
{
    public interface IMovieService
    {
        Task<IEnumerable<MovieDto>> GetAllAsync(CancellationToken cancellationToken = default);        
        Task<MovieDetailsDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<PagedResult<MovieDto>> GetPagedAsync(PagingParameters pagingParameters, CancellationToken cancellationToken = default);
        Task<MovieDto> CreateAsync(MovieCreateDto createDto, CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
        Task<bool> UpdateAsync(int id, MovieUpdateDto updateDto, CancellationToken cancellationToken = default);
    }
}
