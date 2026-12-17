using System;
using System.Collections.Generic;
using System.Text;

namespace MovieCore.Entities
{
    public class Genre
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        // 1:M - a genre can be used by many movies
        public ICollection<Movie> Movies { get; set; } = new List<Movie>();
    }
}
