namespace Website.BLL.DTOs
{
	public class GameKeyDTO
	{
		public required int UserId { get; set; }
		public required int GameId { get; set; }
		public required string ActivationCode { get; set; }
		public required string TransactionHash { get; set; }
		public DateTime? PurchaseDate { get; set; }
		public required string GameTitle { get; set; }
	}
}
