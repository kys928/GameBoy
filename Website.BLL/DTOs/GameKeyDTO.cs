namespace Website.BLL.DTOs
{
	public class GameKeyDTO
	{
		public int UserId { get; set; }
		public int GameId { get; set; }
		public required string ActivationCode { get; set; }
		public required string TransactionHash { get; set; }
		public DateTime? PurchaseDate { get; set; }
		public required string GameTitle { get; set; }
	}
}
