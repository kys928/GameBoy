namespace Website.DAL.DataModel
{
    public class GenreWithGames
    {
        public int Id { get; set; }
        public required string Genre { get; set; }
        public required string Image { get; set; }
        public List<GameWithGenre>? Games { get; set; }
    }
}
