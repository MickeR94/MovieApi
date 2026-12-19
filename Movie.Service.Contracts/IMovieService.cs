using System;
using System.Collections.Generic;
using System.Text;
using MovieCore.DTOs;

namespace Movie.Service.Contracts
{
    public interface IMovieService
    {
        Task<IEnumerable<MovieDto>> GetAllAsync(CancellationToken cancellationToken = default);        
        Task<MovieDetailsDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<PagedResult<MovieDto>> GetPagedAsync(PagingParameters pagingParameters, CancellationToken cancellationToken = default);
        Task<MovieDto> CreateAsync(MovieCreateDto createDto, CancellationToken cancellationToken = default);
        Task DeleteAsync(int id, CancellationToken cancellationToken = default);
        Task UpdateAsync(int id, MovieUpdateDto updateDto, CancellationToken cancellationToken = default);
        Task<MoviePatchDto> GetMovieForPatchAsync(int id, CancellationToken cancellationToken = default);
        Task PatchMovieAsync(int id, MoviePatchDto dto, CancellationToken cancellationToken = default);
    }
}
