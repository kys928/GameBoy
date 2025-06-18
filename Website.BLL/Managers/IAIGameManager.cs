using Website.DAL.DataModel;

namespace Website.BLL.Managers
{
    public interface IAIGameManager
    {
        Task<List<GameWithTitle>> GetUserSearchHistory(int userId);
        Task RecordSuccessfulSearch(int userId, int gameId);
        Task<List<GameWithTitle>> GetGamesByTitle(List<string> titles);
    }
}
