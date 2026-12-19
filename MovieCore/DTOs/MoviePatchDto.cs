using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace MovieCore.DTOs
{
    public class MoviePatchDto
    {
        [Required]
        [StringLength(100, MinimumLength = 1)]
        public string Title { get; set; } = string.Empty;

        [Range(1888, 2100)]
        public int Year { get; set; }

        [Range(1, 600)]
        public int Duration { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "GenreId is required")]
        public int GenreId { get; set; }

        [Required]
        public MovieDetailsPatchDto Details { get; set; } = new();
    }

    public class MovieDetailsPatchDto
    {
        [Required]
        [StringLength(1000)]
        public string Synopsis { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Language { get; set; } = string.Empty;

        [Range(0, 1_000_000_000, ErrorMessage = "Budget can not be negative.")]
        public decimal Budget { get; set; }
    }
}
