namespace MovieApiProject.Models
{
    public class Bookmark
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int MovieId { get; set; }
        public Movie? Movie { get; set; }
        public User? User { get; set; }
    }
}