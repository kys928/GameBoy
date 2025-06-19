using Website.DAL.DataModel;
using Website.DAL.Models;

namespace Website.BLL.Services.Homepage
{
	public interface IHomePageService
	{
		Task<List<GameWithTitle>> GetGamesByTitle(int count = 10);
		Task<List<GenreWithGames>> GetGamesByGenreAsync();
		Task<List<string>> GetTrailersWithFallbackAsync();
		string GetYouTubeVideoId(string url);
		List<string> ExtractAllYouTubeVideoIds(List<string> trailers);
		Task AddUserAsync(User user);
		Task<bool> UserExistsAsync(string email);
		Task<User> ValidateUserAsync(string email, string password);

	}
}
