namespace Website.DAL
{
	public interface IDataRepository
	{
		Task<List<int>> GetGameIDAsync();
		Task<List<string>> GetGameTitlesAsync();
		Task<List<double>> GetGameRatingsAsync();
		Task<List<string>> GetGameGenresAsync();
		Task<List<string>> GetGameSummeriesAsync();
		Task<List<string>> GetGameReviewsAsync();
		Task<List<string>> GetGameImagesAsync();
		Task<List<string>> GetGameMoviesAsync();

	}
}
