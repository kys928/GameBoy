using Website.DAL.DataModel;
using Website.DAL.Models;

namespace Website.DAL.DataRepo
{
    public interface IDataRepository
    {
        Task<Games> GetGameByIdAsync(int id);
        Task<List<int>> GetGameIDAsync();
        Task<List<string>> GetGameTitlesAsync();
        Task<List<double?>> GetGameRatingsAsync();
        Task<List<GameWithTitle>> GetGamesByTitleAsync();
        Task<List<SearchedGames>> GetSearchedGames();
        Task<List<GameWithRating>> GetGamesWithRatingsAsync();
        Task<List<GenreWithGames>> GetGamesByGenreAsync();
        Task<List<string>> GetGameGenresAsync();
        Task<List<string>> GetGameSummeriesAsync();
        Task<List<string>> GetGameReviewsAsync();
        Task<List<string>> GetGameImagesAsync();
        Task<List<string>> GetGameMoviesAsync();

    }
}
