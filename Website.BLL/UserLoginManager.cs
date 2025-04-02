using Microsoft.EntityFrameworkCore;
using Website.DAL.Models;


namespace Website.DAL
{
	public class UserLoginManager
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
				Console.WriteLine("Adding user: " + user.Email);

			}

		}

		public async Task<bool> UserExistsAsync(string email)
		{
			return await _context.Users.AnyAsync(u => u.Email == email);
		}

	}
}


