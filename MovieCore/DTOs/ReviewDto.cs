using System.ComponentModel.DataAnnotations;

namespace MovieCore.DTOs
{
    public class ReviewDto
    {
        public int Id { get; set; }
        public int MovieId { get; set; }
        public required string ReviewerName { get; set; }        
        public string Comment { get; set; } = string.Empty;       
        public int Rating { get; set; }
    }
}
