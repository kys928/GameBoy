using Website.DAL.Models;

namespace Website.DAL.PurchaseRepo
{
    public interface IPurchaseRepository
    {
        Task<bool> AddGameKeyAsync(GameKey key);
        Task<bool> UserOwnsGameKeyAsync(int userId, int gameId);
        Task<List<Games>> GetGameKeysByUserIdAsync(int userId);
    }
}
