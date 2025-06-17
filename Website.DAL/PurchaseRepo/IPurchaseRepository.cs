using Website.DAL.Models;

namespace Website.DAL.PurchaseRepo
{
	public interface IPurchaseRepository
	{
		Task<bool> AddGameKeyAsync(GameKey key);
		Task<bool> UserOwnsGameKeyAsync(int userId, int gameId);
		Task<List<GameKey>> GetGameKeysByUserIdAsync(int userId);
		Task<GameKey> GetGameKeyAsync(int userId, int gameId);
		Task<GameKey> GetAvailableGameKeyAsync(int gameId);
		Task<bool> AssignGameKeyToUserAsync(int userId, int gameId, string transactionHash);


	}
}
