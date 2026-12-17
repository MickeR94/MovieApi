using System;
using System.Collections.Generic;
using System.Text;

namespace MovieCore.DomainContracts
{
    public interface IUnitOfWork
    {
        IMovieRepository Movies { get; }
        IActorRepository Actors { get; }
        IReviewRepository Reviews { get; }
        IGenreRepository Genres { get; }
        Task CompleteAsync();
    }
}
