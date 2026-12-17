using System;
using System.Collections.Generic;
using System.Text;
using MovieCore.DTOs;

namespace Movie.Service.Contracts
{
    public interface IActorService
    {
        Task<IEnumerable<ActorDto>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<PagedResult<ActorDto>> GetPagedAsync(PagingParameters pagingParameters, CancellationToken cancellationToken = default);
        Task<ActorDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default); // ?  since the return type must be able to be null
        Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
        Task<ActorDto> CreateAsync(ActorCreateDto createDto, CancellationToken cancellationToken = default);
        Task<bool> UpdateAsync(int id, ActorUpdateDto updateDto, CancellationToken cancellationToken = default);
        Task<ActorDto?> AddToMovieAsync(int movieId, int actorId, CancellationToken cancellationToken = default);
    }
}
