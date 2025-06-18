using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;
using Website.DAL.Models;

namespace Website.DAL.GameRepo
{
	public class GameRepository : IGameRepository
	{
		private readonly MyDbContexts.MyDbContext _context;

		public GameRepository(MyDbContexts.MyDbContext context)
		{
			_context = context;
		}

		public async Task<Games> GetGameByIdAsync(int id)
		{
			return await _context.Games.Where(g => g.GameID == id).FirstOrDefaultAsync();
		}

		private string ExtractYouTubeVideoId(string url)
		{
			if (string.IsNullOrWhiteSpace(url)) return string.Empty;

			var match = Regex.Match(url, @"(?:youtube\.com\/(?:.*v=|.*\/v\/|.*embed\/)|youtu\.be\/)([^&\n?#]+)");
			return match.Success ? match.Groups[1].Value : string.Empty;
		}

		public async Task<List<string>> GetGameGenresAsync()
		{
			return await _context.Games.Select(g => g.Genres).ToListAsync();
		}

		public async Task<List<string>> GetGameSummeriesAsync()
		{
			return await _context.Games.Select(g => g.Summary).ToListAsync();
		}

		public async Task<List<string>> GetGameReviewsAsync()
		{
			return await _context.Games.Select(g => g.Reviews).ToListAsync();
		}

		public async Task<List<string>> GetGameImagesAsync()
		{
			return await _context.Games.Where(g => g.Image != null).Select(g => g.Image ?? string.Empty).ToListAsync();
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
				Console.WriteLine($"Error fetching trailers: {ex.Message}");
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
	}
}
