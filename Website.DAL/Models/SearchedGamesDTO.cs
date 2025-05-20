namespace Website.DAL.Models
{
	public class SearchedGamesDTO
	{
		public int Id { get; set; }
		public required string Title { get; set; }
		public required string Image { get; set; }
		public double? Rating { get; set; }

	}
}
