using Website.DAL.DataModel;
using Website.DAL.Models;

namespace Website.DAL.UserHomePageRepo
{
	public interface IUserHomePageRepository
	{
		Task<User> GetUserDetailsAync(int userId);
		Task UpdateUserAsync(User user);

		Task<User> GetUserPasswordAsync(int userId);
		Task<bool> UpdateUserPasswordAsync(int userId, string newPasswordHash);

		Task<List<GameWithTitle>> GetSearchedGames();
		Task<List<string>> GetGameMoviesAsync();
		Task<List<Games>> GetGamesByIdsAsync(IEnumerable<int> gameIds);
	}

}
