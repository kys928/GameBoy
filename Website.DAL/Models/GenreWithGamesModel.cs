namespace Website.DAL.Models
{
    public class GenreWithGamesModel
    {
        public int Id { get; set; }
        public required string Genre { get; set; }
        public required string Image { get; set; }
        public List<GameWithGenreModel>? Games { get; set; }
    }
}
