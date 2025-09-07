namespace MovieApiProject.Models
{
    public class Review
    {
        public int Id { get; set; }
        public int MovieId { get; set; }
        public int UserId { get; set; }
        public Movie? Movie { get; set; }
        public string? ReviewerName { get; set; }
        public string? Comment { get; set; }
        public int Rating { get; set; } 
    }
}