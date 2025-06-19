using Website.DAL.DataModel;

namespace Website.DAL.DataRepo
{
	public interface IDataRepository
	{

		Task<List<int>> GetGameIDAsync();
		Task<List<string>> GetGameTitlesAsync();
		Task<List<double?>> GetGameRatingsAsync();
		Task<List<GameWithTitle>> GetGamesByTitleAsync();
		Task<List<GameWithTitle>> GetSearchedGames();
		Task<List<GameWithRating>> GetGamesWithRatingsAsync();
		Task<List<GenreWithGames>> GetGamesByGenreAsync();
		Task<List<string>> GetGameMoviesAsync();

	}
}
