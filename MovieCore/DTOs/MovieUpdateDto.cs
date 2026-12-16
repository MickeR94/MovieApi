using System.ComponentModel.DataAnnotations;

namespace MovieCore.DTOs
{
    public class MovieUpdateDto
    {
        // It's onlny possible to update the title now. Would be better to be able to update more fields
        [StringLength(50, MinimumLength = 1, ErrorMessage = "Filmtiteln får vara -50 tecken")]
        public string Title { get; set; }        
    }
}
