using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace MovieCore.DTOs
{
    public class ReviewCreateDto
    {        
        [Required(ErrorMessage = "Namn på recensenten måste vara med")]
        public required string ReviewerName { get; set; }
        public string Comment { get; set; } = string.Empty;
        [Range(1, 5, ErrorMessage = "Value for {0} must be between {1} and {2}")] 
        public required int Rating { get; set; }
    }
}
