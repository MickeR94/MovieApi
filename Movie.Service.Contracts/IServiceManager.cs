using System;
using System.Collections.Generic;
using System.Text;

namespace Movie.Service.Contracts
{
    public interface IServiceManager
    {
        IActorService ActorService { get; }
        IMovieService MovieService { get; }
        IReviewService ReviewService { get; }
    }
}
