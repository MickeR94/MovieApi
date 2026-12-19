using Movie.Service.Contracts;
using MovieCore.DomainContracts;
using MovieCore.DTOs;
using MovieCore.Exceptions;
using MovieCore.Rules;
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

        public async Task<ActorDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var actor = await _unitOfWork.Actors.GetAsync(id)
                ?? throw new NotFoundException($"No actor with id {id} was found");            

            return new ActorDto
            {
                Id = actor.Id,
                Name = actor.Name,
                BirthYear = actor.BirthYear
            };           
           
        }

        public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var actor = await _unitOfWork.Actors.GetAsync(id)
                ?? throw new NotFoundException($"No actor with id {id} was found");           

            _unitOfWork.Actors.Remove(actor);
            await _unitOfWork.CompleteAsync();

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

        public async Task UpdateAsync(int id, ActorUpdateDto updateDto, CancellationToken cancellationToken = default)
        {
            var actor = await _unitOfWork.Actors.GetAsync(id)
                ?? throw new NotFoundException($"No actor with the id {id} was found");            
                        
            actor.Name = updateDto.Name;
            actor.BirthYear = updateDto.BirthYear;
            await _unitOfWork.CompleteAsync();
            
        }

        public async Task<ActorDto> AddToMovieAsync(int movieId, int actorId, CancellationToken cancellationToken = default)
        {
            var movie = await _unitOfWork.Movies.GetWithActorsAsync(movieId)
                ?? throw new NotFoundException($"No movie matching the id {movieId} was found");
            

            var actor = await _unitOfWork.Actors.GetAsync(actorId)
                ?? throw new NotFoundException($"No actor with the id {actorId} was found");
            
            if (movie.Actors.Contains(actor))
            {
                throw new ConflictException($"The actor {actor.Name} is already in the movie {movie.Title}.");
            }

            if (MovieRules.IsDocumentary(movie.Genre.Name) && movie.Actors.Count >= MovieRules.MaxActorsInDocumentary)
            {
                throw new BadRequestException($"A documentary can not have more than {MovieRules.MaxActorsInDocumentary} actors");
            }

            movie.Actors.Add(actor);
            await _unitOfWork.CompleteAsync();

            return new ActorDto
            {
                Id = actor.Id,
                Name = actor.Name,
                BirthYear = actor.BirthYear
            };
        }
    }
}
