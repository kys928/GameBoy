using Microsoft.EntityFrameworkCore;


namespace Website.DAL
{
	public class DataRepository : IDataRepository
	{
		private readonly MyDbContext _context;

		public DataRepository(MyDbContext context)
		{
			_context = context;
		}

		public async Task<List<int>> GetGameIDAsync()
		{
			return await _context.Games.Select(g => g.GameID).ToListAsync();
		}

		public async Task<List<string>> GetGameTitlesAsync()
		{
			return await _context.Games.Select(g => g.Title).ToListAsync();

		}

		public async Task<List<double>> GetGameRatingsAsync()
		{
			return await _context.Games.Select(g => g.Rating).ToListAsync();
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
			return await _context.Games.Select(g => g.Image).ToListAsync();
		}

		public async Task<List<string>> GetGameMoviesAsync()
		{
			var movies = await _context.Games.Where(g => !string.IsNullOrEmpty(g.Movies)).Select(g => g.Movies).ToListAsync();

			// Split the comma-separated URLs into individual lists of URLs
			var splitMovies = movies
				.SelectMany(movies => movies.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries).Select(url => url.Trim()).Where(url => !string.IsNullOrEmpty(url))).ToList();

			return splitMovies;
		}
	}
}
