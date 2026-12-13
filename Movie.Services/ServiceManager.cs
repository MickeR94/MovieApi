using Movie.Service.Contracts;
using MovieCore.DomainContracts;
using System;
using System.Collections.Generic;
using System.Text;

namespace Movie.Services
{
    public class ServiceManager : IServiceManager
    {
        public IMovieService MovieService { get; }
        public IActorService ActorService { get; }
        public IReviewService ReviewService { get; }

        public ServiceManager(IUnitOfWork unitOfWork)
        {
            // Creating instances of the different services
            MovieService = new MovieService(unitOfWork);
            ActorService = new ActorService(unitOfWork);
            ReviewService = new ReviewService(unitOfWork);
        }
    }
}
