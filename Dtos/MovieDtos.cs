namespace MovieApiProject.Dtos
{
    public class MovieReadDto
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? Genre { get; set; }
        public int Rating { get; set; }
        public DateTime ReleaseDate { get; set; }
    }

    public class MovieCreateDto
    {
        public string? Title { get; set; }
        public string? Genre { get; set; }
        public int Rating { get; set; }
        public DateTime ReleaseDate { get; set; }
    }

    public class MovieUpdateDto
    {
        public string? Title { get; set; }
        public string? Genre { get; set; }
        public int Rating { get; set; }
        public DateTime ReleaseDate { get; set; }
    }
}
