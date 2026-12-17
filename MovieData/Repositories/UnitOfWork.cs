using MovieCore.DomainContracts;
using System;
using System.Collections.Generic;
using System.Text;


namespace MovieData.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly MovieApiContext _context;

        public UnitOfWork(MovieApiContext context)
        {
            _context = context;

            Movies = new MovieRepository(_context);
            Actors = new ActorRepository(_context);
            Reviews = new ReviewRepository(_context);
            Genres = new GenreRepository(_context);
        }

        
        public IMovieRepository Movies { get; }
        public IActorRepository Actors { get; }
        public IReviewRepository Reviews { get; }
        public IGenreRepository Genres { get; }


        public async Task CompleteAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
