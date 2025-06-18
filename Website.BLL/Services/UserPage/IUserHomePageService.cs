using Website.BLL.DTOs;
using Website.DAL.DataModel;
using Website.DAL.Models;

namespace Website.BLL.Services.UserPage
{
	public interface IUserHomePageService
	{
		Task<List<GameWithTitle>> GetGamesByTitle(int count = 10);
		Task<List<GenreWithGames>> GetGamesByGenreAsync();
		Task<List<string>> GetTrailersWithFallbackAsync();
		string GetYouTubeVideoId(string url);
		List<string> ExtractAllYouTubeVideoIds(List<string> trailerUrls);
		Task<bool> UserExistsAsync(string email);
		Task<User> ValidateUserAsync(string email, string password);
		Task<UserDTO> GetUserDetailsAsync(int userId);
		Task UpdateUserAsync(UserDTO userDto);
		Task<bool> ChangePasswordAsync(PasswordChangeDTO dto);
		Task<List<GameWithTitle>> SearchGamesAsync(string searched);
		Task<List<GameWithTitle>> GetGamesOwnedByUserAsync(int userId);
	}
}
