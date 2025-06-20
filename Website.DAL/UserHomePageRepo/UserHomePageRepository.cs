using Microsoft.EntityFrameworkCore;
using Website.DAL.DataModel;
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

	public async Task<List<Games>> GetGamesByIdsAsync(IEnumerable<int> gameIds)
	{
		return await _context.Games
			.Where(g => gameIds.Contains(g.GameID))
			.ToListAsync();
	}


	public async Task UpdateUserAsync(User user)
	{
		var existingUser = await _context.Users.FindAsync(user.Id);
		if (existingUser == null)
		{
			throw new Exception("User not found");
		}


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


	public async Task<Games> GetGameByIdAsync(int id)
	{
		return await _context.Games.Where(g => g.GameID == id).FirstOrDefaultAsync();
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

	public async Task<List<GameWithTitle>> GetSearchedGames()
	{
		var games = await _context.Games
			.Where(g => g.Rating != null && !string.IsNullOrEmpty(g.Image))
			.Select(g => new GameWithTitle
			{
				Id = g.GameID,
				Image = g.Image,
				Title = g.Title,

			})
			.ToListAsync();

		  // Debug output
		return games;
	}

	public async Task<List<string>> GetGameMoviesAsync()
	{
		try
		{
			var movies = await _context.Games
				.Where(g => !string.IsNullOrEmpty(g.Movies))
				.Select(g => g.Movies)
				.ToListAsync();

			if (movies == null || !movies.Any())
			{
				return GetDefaultTrailers();
			}

			// Process the movie URLs
			var splitMovies = movies
				.SelectMany(movieString => movieString.Split(
					new[] { '\n', '\r' },
					StringSplitOptions.RemoveEmptyEntries)
				)
				.Select(url => url.Trim())
				.Where(url => !string.IsNullOrEmpty(url) && IsValidVideoUrl(url))
				.ToList();

			return splitMovies.Any() ? splitMovies : GetDefaultTrailers();
		}
		catch (Exception ex)
		{
			// Log the error
			
			return GetDefaultTrailers();
		}
	}

	private List<string> GetDefaultTrailers()
	{
		return new List<string>
			{
				"/Videos/ForHonor.mp4"
			};
	}

	private bool IsValidVideoUrl(string url)
	{
		return url.StartsWith("http") || url.StartsWith("/Videos/");
	}

	public async Task<List<GameWithRating>> GetGamesWithRatingsAsync()
	{
		return await _context.Games
			.Where(g => g.Movies != null)
			.Select(g => new GameWithRating
			{
				Id = g.GameID,
				Image = g.Image ?? "eldenbing.jpg",
				Rating = g.Rating ?? 0.0,
				Movie = g.Movies
			}).ToListAsync();
	}
}
