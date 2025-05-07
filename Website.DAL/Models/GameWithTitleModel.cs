namespace Website.DAL.Models
{
    public class GameWithTitleModel
    {
        public int Id { get; set; }
        public required string Title { get; set; }
        public required string Image { get; set; }
    }
}
