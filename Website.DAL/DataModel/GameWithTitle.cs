namespace Website.DAL.DataModel
{
    public class GameWithTitle
    {
        public int Id { get; set; }
        public required string Title { get; set; }
        public required string Image { get; set; }
    }
}
