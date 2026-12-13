namespace MovieCore.DTOs
{
    public class MovieDto
    {
        public int Id { get; set; } // Client will be able to tell which Id a movie has and call /details for it
        public string Title { get; set; } = string.Empty;
        public int Year { get; set; }
        public string Genre { get; set; } = string.Empty;
        public int Duration { get; set; }
    }
}
