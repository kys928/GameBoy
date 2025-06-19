using Website.DAL.Models;

namespace Website.BLL.Managers
{
	public interface IUserLoginManager
	{
		Task AddUserAsync(User user);
		Task<bool> UserExistsAsync(string email);
		Task<User?> GetUserByEmailAsync(string email);
		Task<User?> ValidateUserAsync(string email, string password);
	}
}
