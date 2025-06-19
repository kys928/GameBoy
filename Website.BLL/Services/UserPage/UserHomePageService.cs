using System.Text.RegularExpressions;
using Website.BLL.DTOs;
using Website.BLL.Managers;
using Website.DAL.DataModel;
using Website.DAL.DataRepo;
using Website.DAL.Models;
using Website.DAL.PurchaseRepo;
using Website.DAL.UserHomePageRepo;

namespace Website.BLL.Services.UserPage
{

	public class UserHomePageService : IUserHomePageService
	{
		private readonly IDataRepository _repository;
		private readonly IUserHomePageRepository _userHomePageRepository;
		private readonly IUserLoginManager _userLoginManager;
		private readonly IPurchaseRepository _purchaseRepository;

		public UserHomePageService(IDataRepository repository, IUserLoginManager userLoginManager, IUserHomePageRepository userHomePageRepository, IPurchaseRepository purchaseRepository)
		{
			_repository = repository;
			_userLoginManager = userLoginManager;
			_userHomePageRepository = userHomePageRepository;
			_purchaseRepository = purchaseRepository;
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
			return await _userHomePageRepository.GetGameMoviesAsync();
		}

		public string GetYouTubeVideoId(string url)
		{
			if (string.IsNullOrWhiteSpace(url))
			{
				return string.Empty;
			}

			// Handle both YouTube URLs and local video paths
			if (url.StartsWith("/Videos/"))
			{
				return Path.GetFileNameWithoutExtension(url);
			}

			var match = Regex.Match(url,
				@"(?:youtube\.com\/(?:.*v=|.*\/v\/|.*embed\/)|youtu\.be\/)([^&\n?#]+)");
			return match.Success ? match.Groups[1].Value : string.Empty;
		}

		public List<string> ExtractAllYouTubeVideoIds(List<string> trailers)
		{
			if (trailers == null || !trailers.Any())
			{
				return new List<string> { "ForHonor" }; // Default ID
			}

			return trailers
				.Select(GetYouTubeVideoId)
				.Where(id => !string.IsNullOrEmpty(id))
				.ToList();
		}

		public async Task<List<GameWithTitle>> SearchGamesAsync(string searched)
		{
			var games = await _userHomePageRepository.GetSearchedGames();

			var searchedGames = games
				.Where(game => game.Title.Contains(searched, StringComparison.OrdinalIgnoreCase))
				.ToList();

			return searchedGames;
		}

		public async Task<bool> UserExistsAsync(string email)
		{
			return await _userLoginManager.UserExistsAsync(email);
		}

		public async Task<User> ValidateUserAsync(string email, string password)
		{
			return await _userLoginManager.ValidateUserAsync(email, password);
		}

		public async Task<UserDTO> GetUserDetailsAsync(int userId)
		{
			var user = await _userHomePageRepository.GetUserDetailsAync(userId);
			if (user == null) return null;

			return new UserDTO
			{
				UserId = user.Id,
				Name = user.Name,
				Email = user.Email,
				Password = user.Password,

			};
		}

		public async Task UpdateUserAsync(UserDTO userDto)
		{
			var user = new User
			{
				Id = userDto.UserId,
				Name = userDto.Name,
				Email = userDto.Email,
				Password = userDto.Password // Already hashed if required
			};

			await _userHomePageRepository.UpdateUserAsync(user);
		}

		public async Task<bool> ChangePasswordAsync(PasswordChangeDTO dto)
		{
			// 1. Get existing password hash from repository
			var userPassword = await _userHomePageRepository.GetUserPasswordAsync(dto.UserId);

			// 2. Validate user exists and has password (not OAuth)
			if (userPassword == null || string.IsNullOrEmpty(userPassword.Password))
				return false;

			// 3. Verify current password (business logic)
			if (!BCrypt.Net.BCrypt.Verify(dto.CurrentPassword, userPassword.Password))
				return false;

			// 4. Hash new password (business logic)
			var newPasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);

			// 5. Update via repository
			return await _userHomePageRepository.UpdateUserPasswordAsync(dto.UserId, newPasswordHash);

		}

		public async Task<List<GameWithTitle>> GetGamesOwnedByUserAsync(int userId)
		{
			var ownedGames = await _purchaseRepository.GetGameKeysByUserIdAsync(userId);

			if (ownedGames == null || !ownedGames.Any())
			{
				return new List<GameWithTitle>();
			}

			var gameIds = ownedGames.Select(o => o.GameId).Distinct();
			var games = await _userHomePageRepository.GetGamesByIdsAsync(gameIds);

			return games.Select(game => new GameWithTitle
			{
				Id = game.GameID,
				Title = game.Title,
				Image = game.Image
			}).ToList();
		}
	}
}