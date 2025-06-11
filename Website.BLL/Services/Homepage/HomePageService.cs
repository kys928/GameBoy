using System.Text.RegularExpressions;
using Website.BLL.Managers;
using Website.DAL.DataModel;
using Website.DAL.DataRepo;
using Website.DAL.Models;

namespace Website.BLL.Services.Homepage
{
	public class HomePageService
	{
		private readonly IDataRepository _repository;
		//private readonly RegistrationController _registration;
		private readonly UserLoginManager _userLoginManager;

		public HomePageService(IDataRepository repository, UserLoginManager userLoginManager)
		{
			_repository = repository;

			_userLoginManager = userLoginManager;
		}

		public async Task<List<GameWithTitle>> GetGamesByTitle(int count = 10)
		{
			var gamesWithRatings = await _repository.GetGamesByTitleAsync();
			return gamesWithRatings
				.OrderByDescending(g => g.Title)
				.Take(count)
				.ToList();
		}

		public async Task<List<GenreWithGames>> GetGamesByGenreAsync()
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

		public async Task AddUserAsync(User user)
		{
			await _userLoginManager.AddUserAsync(user);
		}

		public async Task<bool> UserExistsAsync(string email)
		{
			return await _userLoginManager.UserExistsAsync(email);
		}

		public async Task<User> ValidateUserAsync(string email, string password)
		{
			return await _userLoginManager.ValidateUserAsync(email, password);
		}
	}
}
