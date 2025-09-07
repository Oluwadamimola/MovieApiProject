namespace MovieApiProject.Dtos
{
    public class ReviewReadDto
    {
        public int Id { get; set; }
        public int MovieId { get; set; }
        public int UserId { get; set; }
        public string? ReviewerName { get; set; }
        public string? Comment { get; set; }
        public int Rating { get; set; }
    }
    public class ReviewCreateDto
    {
        public int MovieId { get; set; }
        public int UserId { get; set; }
        public string? ReviewerName { get; set; }
        public string? Comment { get; set; }
        public int Rating { get; set; }
    }
    public class ReviewUpdateDto
    {
        public int UserId { get; set; }
        public string? ReviewerName { get; set; }
        public string? Comment { get; set; }
        public int Rating { get; set; }
    }
}
