namespace Website.DAL.Models
{
    public class GameWithGenreDTO
    {
        public int Id { get; set; }
        public required string Genre { get; set; }
        public required string Image { get; set; }
        public required string Movie { get; set; }
    }

    public class GenreWithGamesDTO
    {
        public int Id { get; set; }
        public required string Genre { get; set; }
        public required string Image { get; set; }
        public List<GameWithGenreDTO> Games { get; set; }
    }
}
