using MovieCore.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MovieCore.DomainContracts
{
    public interface IGenreRepository
    {
        Task<Genre?> GetAsync(int id);
    }
}
