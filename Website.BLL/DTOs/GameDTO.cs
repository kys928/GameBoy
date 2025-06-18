namespace Website.BLL.DTOs
{
	public class GameDTO
	{
		public required int GameID { get; set; }
		public required string Title { get; set; }
		public string? Reviews { get; set; }
		public double? Rating { get; set; }
		public string? Summary { get; set; }
		public string? Genres { get; set; }
		public string? Movies { get; set; }
		public string? Image { get; set; }
	}
}
