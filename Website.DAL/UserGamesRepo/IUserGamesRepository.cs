using Website.DAL.Models;

namespace Website.DAL.UserGames
{
    public interface IUserGamesRepository
    {
        Task<bool> AddUserGameAsync(GameKey key);
        Task<bool> UserOwnsGameAsync(int userId, int gameId);
        Task<List<Games>> GetGamesByUserIdAsync(int userId);

    }

}
