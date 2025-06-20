using Microsoft.EntityFrameworkCore;
using Website.DAL.Models;
using Website.DAL.MyDbContexts;

namespace Website.BLL.Managers
{
	public class UserLoginManager : IUserLoginManager
	{
		private readonly MyDbContext _context;

		public UserLoginManager(MyDbContext context)
		{
			_context = context;
		}

		public async Task AddUserAsync(User user)
		{
			
			if (!await UserExistsAsync(user.Email))
			{
				
				_context.Users.Add(user);
				await _context.SaveChangesAsync();
				
			}
			else
			{
				
			}
		}

		public async Task<bool> UserExistsAsync(string email)
		{
			
			return await _context.Users.AnyAsync(u => u.Email == email);
		}

		public async Task<User?> GetUserByEmailAsync(string email)
		{
			
			return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
		}

		public async Task<User> ValidateUserAsync(string email, string password)
		{
			var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
			if (user == null) return null;

			bool isPasswordValid = BCrypt.Net.BCrypt.Verify(password, user.Password);
			return isPasswordValid ? user : null;
		}

	}
}
