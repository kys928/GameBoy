namespace Website.DAL.DataModel
{
    public class GameWithGenre
    {
        public int Id { get; set; }
        public required string Genre { get; set; }
        public required string Image { get; set; }
        public required string Movie { get; set; }
    }
}
