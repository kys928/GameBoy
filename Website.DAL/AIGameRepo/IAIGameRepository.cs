using Website.DAL.DataModel;

namespace Website.DAL.AIGameRepo
{
    public interface IAIGameRepository
    {
        Task<List<GameWithTitle>> GetGamesByTitleAsync();
        Task<List<GameWithTitle>> GetUserSearchedGamesAsync(int userId);
        Task AddSearchedGameAsync(int userId, int gameId);
    }
}
