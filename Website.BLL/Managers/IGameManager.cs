using Website.BLL.DTOs;

namespace Website.BLL.Managers
{
	public interface IGameManager
	{

		Task<GameDTO> GetGameMetaData(int gameId);
		string? GetYouTubeVideoId(string url);
		//Task<List<string>> GetGameTitlesAsync();
		//Task<List<double?>> GetGameRatingsAsync();
		Task<List<string>> GetGameGenresAsync();
		Task<List<string>> GetGameSummeriesAsync();
		Task<List<string>> GetGameReviewsAsync();
		Task<List<string>> GetGameImagesAsync();
		Task<List<string>> GetGameMoviesAsync();
	}
}








