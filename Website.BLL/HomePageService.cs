using System.Text.RegularExpressions;
using Website.DAL;
using Website.DAL.Models;

namespace Website.BLL
{
	public class HomePageService
	{
		private readonly IDataRepository _repository;
		private readonly Registration _registration;

		public HomePageService(IDataRepository repository, Registration registration)
		{
			_repository = repository;
			_registration = registration;
		}

		public async Task<List<GameWithTitleModel>> GetGamesByTitle(int count = 10)
		{
			var gamesWithRatings = await _repository.GetGamesByTitleAsync();
			return gamesWithRatings
				.OrderByDescending(g => g.Title)
				.Take(count)
				.ToList();
		}

		public async Task<List<GenreWithGamesModel>> GetGamesByGenreAsync()
		{
			return await _repository.GetGamesByGenreAsync();
		}

		public async Task<List<string>> GetTrailersWithFallbackAsync()
		{
			var trailers = await _repository.GetGameMoviesAsync();

			if (trailers == null || !trailers.Any())
			{
				return new List<string>
				{
					"/Videos/ForHonor.mp4"
				};
			}

			return trailers;
		}

		public string GetYouTubeVideoId(string url)
		{
			var match = Regex.Match(url, @"(?:youtube\.com\/(?:.*v=|.*\/v\/|.*embed\/)|youtu\.be\/)([^&\n?#]+)");
			return match.Success ? match.Groups[1].Value : string.Empty;
		}

		public List<string> ExtractAllYouTubeVideoIds(List<string> trailerUrls)
		{
			return trailerUrls.Select(GetYouTubeVideoId).ToList();
		}

		public async Task<bool> RegisterUserAsync(string name, string email, string password)
		{
			return await _registration.RegisterUser(name, email, password);
		}
	}
}
