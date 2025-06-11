public interface IPurchaseService
{
    Task<bool> PurchaseGameAsync(int userId, int gameId);
}