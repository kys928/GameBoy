using Website.DAL.Models;

namespace Website.DAL.GameRepo
{
	public interface IGameRepository
	{
		Task<Games> GetGameByIdAsync(int id);
		Task<List<string>> GetGameGenresAsync();
		Task<List<string>> GetGameSummeriesAsync();
		Task<List<string>>? GetGameReviewsAsync();

		Task<List<string>> GetGameImagesAsync();
		Task<List<string>> GetGameMoviesAsync();
	}
}
