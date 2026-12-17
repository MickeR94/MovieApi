using System.ComponentModel.DataAnnotations;

namespace MovieCore.DTOs
{
    public class MovieCreateDto
    {
        [Required(ErrorMessage = "Filmnamn måste vara med")]
        public string Title { get; set; }

        [Range(1888,2026, ErrorMessage = "Välj ett giltigt årtal")]
        public int Year { get; set; }
        
        [Range(1, int.MaxValue, ErrorMessage = "Välj en genre")]
        public int GenreId { get; set; }

        // Longest movie ever is 51420 minutes
        [Range(60, 51420, ErrorMessage = "Please enter a valid runtime in minutes")]
        public int Duration { get; set; }

    }
}
