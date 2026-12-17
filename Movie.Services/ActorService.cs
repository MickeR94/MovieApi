using Movie.Service.Contracts;
using MovieCore.DomainContracts;
using MovieCore.DTOs;
namespace Movie.Services
{
    public class ActorService : IActorService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ActorService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<ActorDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var actors = await _unitOfWork.Actors.GetAllAsync();
            var actorDtos = actors.Select(a => new ActorDto
            {
                Id = a.Id,
                Name = a.Name,
                BirthYear = a.BirthYear
            }).ToList();
            return actorDtos;
        }

        public async Task<PagedResult<ActorDto>> GetPagedAsync(PagingParameters pagingParameters, CancellationToken cancellationToken = default)
        {
            var (items, totalCount) = await _unitOfWork.Actors.GetPagedAsync(pagingParameters);

            var dtos = items.Select(a => new ActorDto
            {
                Id = a.Id,
                Name = a.Name,
                BirthYear = a.BirthYear
            }).ToList();

            return new PagedResult<ActorDto>
            {
                Data = dtos,
                Meta = new PagingMetadata
                {
                    TotalItems = totalCount,
                    CurrentPage = pagingParameters.Page,
                    TotalPages = (int)Math.Ceiling(totalCount / (double)pagingParameters.PageSize),
                    PageSize = pagingParameters.PageSize
                }
            };
        }

        public async Task<ActorDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var actor = await _unitOfWork.Actors.GetAsync(id);

            if(actor == null)
            {
                return null;
            }

            return new ActorDto
            {
                Id = actor.Id,
                Name = actor.Name,
                BirthYear = actor.BirthYear
            };           
           
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var actor = await _unitOfWork.Actors.GetAsync(id);
            if(actor == null)
            {
                return false;
            }

            _unitOfWork.Actors.Remove(actor);
            await _unitOfWork.CompleteAsync();

            return true;
        }

        public async Task<ActorDto> CreateAsync(ActorCreateDto createDto, CancellationToken cancellationToken = default)
        {
            var actor = new MovieCore.Entities.Actor
            {
                Name = createDto.Name,
                BirthYear = createDto.BirthYear
            };

            _unitOfWork.Actors.Add(actor);
            await _unitOfWork.CompleteAsync();

            return new ActorDto
            {
                Id = actor.Id,
                Name = actor.Name,
                BirthYear = actor.BirthYear
            };
        }

        public async Task<bool> UpdateAsync(int id, ActorUpdateDto updateDto, CancellationToken cancellationToken = default)
        {
            var actor = await _unitOfWork.Actors.GetAsync(id);
            if(actor == null)
            {
                return false;
            }
                        
            actor.Name = updateDto.Name;
            actor.BirthYear = updateDto.BirthYear;
            await _unitOfWork.CompleteAsync();

            return true;
        }

        public async Task<ActorDto?> AddToMovieAsync(int movieId, int actorId, CancellationToken cancellationToken = default)
        {
            var movie = await _unitOfWork.Movies.GetWithActorsAsync(movieId);
            if (movie == null)
            {
                return null;
            }

            var actor = await _unitOfWork.Actors.GetAsync(actorId);
            if (actor == null)
            {
                return null;
            }

            if (!movie.Actors.Contains(actor))
            {
                movie.Actors.Add(actor);
                await _unitOfWork.CompleteAsync();
            }

            return new ActorDto
            {
                Id = actor.Id,
                Name = actor.Name,
                BirthYear = actor.BirthYear
            };
        }
    }
}
