using Microsoft.EntityFrameworkCore;
using Website.DAL.Models;
using Website.DAL.MyDbContexts;
using Website.DAL.UserHomePageRepo;

public class UserHomePageRepository : IUserHomePageRepository
{
	private readonly MyDbContext _context;

	public UserHomePageRepository(MyDbContext context)
	{
		_context = context;
	}

	public async Task<User> GetUserDetailsAync(int userId)
	{
		var user = await _context.Users.FindAsync(userId);
		return user ?? throw new KeyNotFoundException("User not found");
	}

	public async Task UpdateUserAsync(User user)
	{
		var existingUser = await _context.Users.FindAsync(user.Id);
		if (existingUser == null)
		{
			throw new Exception("User not found");
		}

		// Only update properties that have new values
		if (!string.IsNullOrEmpty(user.Name))
		{
			existingUser.Name = user.Name;
		}

		if (!string.IsNullOrEmpty(user.Email))
		{
			existingUser.Email = user.Email;
		}


		_context.Entry(existingUser).Property(x => x.Name).IsModified =
			!string.IsNullOrEmpty(user.Name);
		_context.Entry(existingUser).Property(x => x.Email).IsModified =
			!string.IsNullOrEmpty(user.Email);

		await _context.SaveChangesAsync();
	}

	public async Task<User> GetUserPasswordAsync(int userId)
	{
		return await _context.Users
			.Where(u => u.Id == userId)
			.Select(u => new User
			{
				Id = u.Id,
				Password = u.Password
			})
			.FirstOrDefaultAsync();
	}

	public async Task<bool> UpdateUserPasswordAsync(int userId, string newPasswordHash)
	{
		var user = await _context.Users.FindAsync(userId);
		if (user == null) return false;

		user.Password = newPasswordHash;
		await _context.SaveChangesAsync();
		return true;
	}

}
