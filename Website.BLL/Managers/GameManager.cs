using System.Text.RegularExpressions;
using Website.BLL.DTOs;
using Website.DAL.DataRepo;
using Website.DAL.GameRepo;

namespace Website.BLL.Managers
{
	public class GameManager : IGameManager
	{
		private readonly IDataRepository _repository;
		private readonly IGameRepository _gameRepository;
		public GameManager(IDataRepository dataRepository, IGameRepository gameRepository)
		{
			_repository = dataRepository;
			_gameRepository = gameRepository;
		}



		public string? GetYouTubeVideoId(string? url)
		{

			if (string.IsNullOrEmpty(url)) return null;

			// Handle youtu.be links
			if (url.Contains("youtu.be"))
			{
				var uri = new Uri(url);
				return uri.Segments.Last();
			}

			// Handle regular YouTube URLs
			var match = Regex.Match(url, @"(?:youtube\.com\/(?:.*v=|.*\/v\/|.*embed\/)|youtu\.be\/)([^&\n?#]+)");


			return match.Success ? match.Groups[1].Value : null;
		}


		//public async Task<List<double?>> GetGameRatingsAsync()
		//{
		//	return await _gameRepository.GetGameRatingsAsync();
		//}

		public async Task<GameDTO> GetGameMetaData(int gameId)
		{
			var game = await _gameRepository.GetGameByIdAsync(gameId);
			if (game == null)
			{
				Console.WriteLine($"Game with ID {gameId} not found.");
				return null;
			}

			var gameDto = new GameDTO
			{
				GameID = game.GameID,
				Title = game.Title,
				Genres = game.Genres,
				Summary = game.Summary,
				Reviews = game.Reviews,
				Rating = game.Rating,
				Image = game.Image,
				Movies = GetYouTubeVideoId(game.Movies)
			};
			return TrimGameMetaData(gameDto);
		}

		private GameDTO TrimGameMetaData(GameDTO gameDto)
		{
			if (gameDto == null) return null;

			// Clean Genres: remove brackets, quotes, and extra spaces
			if (!string.IsNullOrWhiteSpace(gameDto.Genres))
			{
				gameDto.Genres = gameDto.Genres
					.Replace("[", "")
					.Replace("]", "")
					.Replace("'", "")
					.Trim();
			}

			// Clean Summary
			if (!string.IsNullOrWhiteSpace(gameDto.Summary))
			{
				gameDto.Summary = gameDto.Summary.Trim();
			}

			// Clean Reviews
			if (!string.IsNullOrWhiteSpace(gameDto.Reviews))
			{
				gameDto.Reviews = gameDto.Reviews.Trim();
			}


			return gameDto;
		}

		private string ExtractYouTubeVideoId(string url)
		{
			if (string.IsNullOrWhiteSpace(url)) return string.Empty;

			var match = Regex.Match(url, @"(?:youtube\.com\/(?:.*v=|.*\/v\/|.*embed\/)|youtu\.be\/)([^&\n?#]+)");
			return match.Success ? match.Groups[1].Value : string.Empty;
		}

		public async Task<List<string>> GetGameGenresAsync()
		{
			return await _gameRepository.GetGameGenresAsync();
		}

		public async Task<List<string>> GetGameSummeriesAsync()
		{
			return await _gameRepository.GetGameSummeriesAsync();
		}

		public async Task<List<string>> GetGameReviewsAsync()
		{
			return await _gameRepository.GetGameReviewsAsync();
		}

		public async Task<List<string>> GetGameImagesAsync()
		{
			return await _gameRepository.GetGameImagesAsync();
		}

		public async Task<List<string>> GetGameMoviesAsync()
		{
			return await _gameRepository.GetGameMoviesAsync();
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

