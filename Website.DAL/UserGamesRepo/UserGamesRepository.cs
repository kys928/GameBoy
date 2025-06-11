using Microsoft.EntityFrameworkCore;
using Website.DAL.Models;
using Website.DAL.MyDbContexts;
using Website.DAL.UserGames;

public class UserGamesRepository : IUserGamesRepository
{
	private readonly MyDbContext _context;

	public UserGamesRepository(MyDbContext context)
	{
		_context = context;
	}

	public async Task<bool> AddUserGameAsync(GameKey key)
	{
		_context.GameKey.Add(key);
		return await _context.SaveChangesAsync() > 0;
	}

	public async Task<bool> UserOwnsGameAsync(int userId, int gameId)
	{
		return await _context.GameKey.AnyAsync(ug => ug.UserId == userId && ug.GameId == gameId);
	}

	public async Task<List<Games>> GetGamesByUserIdAsync(int userId)
	{
		return await _context.GameKey
		.Include(ug => ug.Game)
		.Where(ug => ug.UserId == userId)
		.Select(ug => ug.Game)
		.ToListAsync();
	}
}
