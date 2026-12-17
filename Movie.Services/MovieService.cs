using Movie.Service.Contracts;
using MovieCore.DomainContracts;
using MovieCore.DTOs;
using MovieCore.Entities;
using MovieCore.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Movie.Services
{
    public class MovieService : IMovieService
    {
        private readonly IUnitOfWork _unitOfWork;

        public MovieService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // GetAllAsync method
        public async Task<IEnumerable<MovieDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var movies = await _unitOfWork.Movies.GetAllAsync();

            var movieDtos = movies.Select(m => new MovieDto
            {
                Id = m.Id,
                Title = m.Title,
                Year = m.Year,
                Duration = m.Duration,
                Genre = m.Genre.Name
            }).ToList();

            return movieDtos;
        }

        public async Task<PagedResult<MovieDto>> GetPagedAsync(PagingParameters pagingParameters, CancellationToken cancellationToken = default)
        {
            // Recieve package and put Items in items, TotalCount in totalCount.
            var (items, totalCount) = await _unitOfWork.Movies.GetPagedAsync(pagingParameters);

            var dtos = items.Select(m => new MovieDto
            {
                Id = m.Id,
                Title = m.Title,
                Year = m.Year,
                Duration = m.Duration,
                Genre = m.Genre.Name
            }).ToList();

            return new PagedResult<MovieDto>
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

        // GetByIdAsync method
        public async Task<MovieDetailsDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var movie = await _unitOfWork.Movies.GetWithDetailsAsync(id)
                ?? throw new NotFoundException($"Movie with id {id} was not found");             

            var dto = new MovieDetailsDto
            {
                Movie = new MovieDto
                {
                    Id = movie.Id,
                    Title = movie.Title,
                    Year = movie.Year,
                    Genre = movie.Genre.Name,
                    Duration = movie.Duration
                },
                MovieStats = new MovieStatsDto
                {
                    Synopsis = movie.MovieDetails?.Synopsis ?? string.Empty,
                    Language = movie.MovieDetails?.Language ?? string.Empty,
                    Budget = movie.MovieDetails?.Budget ?? 0m
                },
                Reviews = movie.Reviews
                .Select(r => new ReviewDto
                {
                    Id = r.Id,
                    MovieId = r.MovieId,
                    ReviewerName = r.ReviewerName,
                    Comment = r.Comment,
                    Rating = r.Rating
                }).ToList(),
                Actors = movie.Actors
                    .Select(a => new ActorDto
                    {
                        Id = a.Id,
                        Name = a.Name,
                        BirthYear = a.BirthYear
                    }).ToList()
            };

            return dto;
        }

        public async Task<MovieDto> CreateAsync(MovieCreateDto createDto, CancellationToken cancellationToken = default)
        {
            var genre = await _unitOfWork.Genres.GetAsync(createDto.GenreId)
                ?? throw new BadRequestException($"Genre with id {createDto.GenreId} does not exist."); 
            
            var movie = new MovieCore.Entities.Movie
            {                
                Title = createDto.Title,
                Year = createDto.Year,
                Genre = genre,
                Duration = createDto.Duration
            };

            _unitOfWork.Movies.Add(movie);
            await _unitOfWork.CompleteAsync();

            return new MovieDto
            {
                Id = movie.Id,
                Title = movie.Title,
                Year = movie.Year,
                Genre = genre.Name,
                Duration = movie.Duration
            };
        }

        public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var movie = await _unitOfWork.Movies.GetAsync(id)
                ?? throw new NotFoundException($"Movie with id {id} was not found.");
            
            _unitOfWork.Movies.Remove(movie);
            await _unitOfWork.CompleteAsync();            
        }

        public async Task UpdateAsync(int id, MovieUpdateDto updateDto, CancellationToken cancellationToken = default)
        {
            // get the movie
            var movie = await _unitOfWork.Movies.GetAsync(id)
                ?? throw new NotFoundException($"Movie with this id {id} was not found");
            

            movie.Title = updateDto.Title; // EF core sees that Title has changed when CompleteAsync is called, so no need for _unitOfWork.Movies.Update
            await _unitOfWork.CompleteAsync();            
        }
    }
            
}
