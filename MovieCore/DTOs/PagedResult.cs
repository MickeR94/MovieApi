using System;
using System.Collections.Generic;
using System.Text;

namespace MovieCore.DTOs
{
    public class PagedResult<T>
    {
        public IEnumerable<T> Data { get; set; } = new List<T>();
        public PagingMetadata Meta { get; set; } = new();
    }

    public class PagingMetadata
    {
        public int TotalItems { get; set; }
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public int PageSize { get; set; }
    }
}
