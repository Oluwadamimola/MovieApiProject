namespace MovieApiProject.Dtos
{
    public class BookmarkCreateDto
    {
        public int UserId { get; set; }  
        public int MovieId { get; set; }  
    }
    public class BookmarkReadDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int MovieId { get; set; }
        public string? Title { get; set; }
    }
}