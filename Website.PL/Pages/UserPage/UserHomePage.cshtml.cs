using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;
using Website.BLL.DTOs;
using Website.BLL.Managers;
using Website.BLL.Services.UserPage;
using Website.DAL.DataModel;
using Website.DAL.Models;

namespace Website.PL.Pages.UserPage
{
    [Authorize]
    public class UserHomePageModel : PageModel
    {

        private readonly IPurchaseService _purchaseService;
        private readonly IUserHomePageService _userHomePageService;
        private readonly IAIGameManager _aiGameManager;

        public List<GameWithTitle>? SearchResults { get; set; }
        public List<GameWithTitle> MyGames { get; set; } = new List<GameWithTitle>();
        public List<GenreWithGames> GenreGames { get; set; } = new List<GenreWithGames>();
        public List<string> MyTrailers { get; set; } = new List<string>();
        public PasswordChangeDTO PasswordChangeDTO { get; set; }
        public List<GameWithTitle> SearchHistory { get; set; } = new List<GameWithTitle>();
        public UserDTO UserDTO { get; set; }
        public List<Games> OwnedGames { get; set; } = new();
        public List<GameKeyDTO> purchaseHistory { get; set; } = new List<GameKeyDTO>();

        public UserHomePageModel(IUserHomePageService userHomePageService, IPurchaseService purchaseService, IAIGameManager aiGameManager)
        {
            _userHomePageService = userHomePageService;

            _purchaseService = purchaseService;
            _aiGameManager = aiGameManager;
        }

        public async Task OnGet()
        {


            Console.WriteLine("OnGet called. Checking user authentication...");
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                int userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
                Console.WriteLine($"User authenticated. UserId: {userId}");
                purchaseHistory = await _purchaseService.GetGameKeysByUserIdAsync(userId);
                Console.WriteLine($"Purchase history retrieved. Count: {purchaseHistory.Count}");
            }
            int id = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            SearchHistory = await _aiGameManager.GetUserSearchHistory(id);
            MyGames = await _userHomePageService.GetGamesOwnedByUserAsync(id);
            MyTrailers = await _userHomePageService.GetTrailersWithFallbackAsync();
            GenreGames = await _userHomePageService.GetGamesByGenreAsync();

            Console.WriteLine($"Data loaded - Games: {MyGames.Count}, Trailers: {MyTrailers.Count}, Genres: {GenreGames.Count}");

        }

        [Authorize]
        public async Task<IActionResult> OnGetAccountDetails()
        {
            Console.WriteLine("OnGetAccountDetails hit!");



            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var user = await _userHomePageService.GetUserDetailsAsync(userId);
            Console.WriteLine($"User is {user.Name}");


            if (user == null)
            {
                Console.WriteLine("User is null");
                MyTrailers = await _userHomePageService.GetTrailersWithFallbackAsync() ?? new List<string>();
                SearchHistory = await _aiGameManager.GetUserSearchHistory(userId);
                MyGames = await _userHomePageService.GetGamesOwnedByUserAsync(userId);
                GenreGames = await _userHomePageService.GetGamesByGenreAsync();
                return NotFound();
            }



            return new JsonResult(new
            {
                user.Name,
                user.Email,
                HasPassword = !string.IsNullOrEmpty(user.Password),
                IsGoogleUser = string.IsNullOrEmpty(user.Password),
                MyTrailers,
                MyGames,
                GenreGames,
                SearchHistory
            });
        }

        public async Task<JsonResult> OnGetSearch(string searched)
        {
            Console.WriteLine($"OnGetSearch called with searched term: {searched}");
            if (!string.IsNullOrEmpty(searched))
            {
                SearchResults = await _userHomePageService.SearchGamesAsync(searched);
                Console.WriteLine($"Search results retrieved. Count: {SearchResults?.Count}");
                var simplifiedResults = SearchResults?.Select(game => new
                {
                    id = game.Id,
                    title = game.Title,
                    image = game.Image
                }).ToList();
                return new JsonResult(simplifiedResults);
            }
            else
            {
                Console.WriteLine("No search term provided.");
                return new JsonResult(new List<GameWithTitle>());
            }
        }

        [Authorize]
        public async Task<IActionResult> OnPostUpdateAsync([FromBody] UserDTO userDto)
        {
            Console.WriteLine("OnPostUpdateAsync called.");

            // First check if userDto is null
            if (userDto == null)
            {
                Console.WriteLine("userDto is null");
                return new JsonResult(new
                {
                    success = false,
                    message = "User data is required"
                });
            }

            // Log received data for debugging
            Console.WriteLine($"Received data - UserId: {userDto.UserId}, Name: {userDto.Name}, Email: {userDto.Email}");

            // Validate model state
            if (!ModelState.IsValid)
            {
                Console.WriteLine("Model state is invalid.");
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                foreach (var error in errors)
                {
                    Console.WriteLine(error);
                }

                return new JsonResult(new
                {
                    success = false,
                    message = "Invalid data",
                    errors = errors,
                    MyTrailers,
                    MyGames,
                    GenreGames
                });
            }

            try
            {
                Console.WriteLine($"Updating user with ID: {userDto.UserId}");
                await _userHomePageService.UpdateUserAsync(userDto);
                int id = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
                // Refresh data after update
                MyTrailers = await _userHomePageService.GetTrailersWithFallbackAsync();
                SearchHistory = await _aiGameManager.GetUserSearchHistory(id);
                MyGames = await _userHomePageService.GetGamesOwnedByUserAsync(id);
                GenreGames = await _userHomePageService.GetGamesByGenreAsync();

                Console.WriteLine("User updated successfully.");
                return new JsonResult(new
                {
                    userDto.UserId,
                    userDto.Name,
                    userDto.Email,
                    userDto.Password,
                    success = true,
                    message = "User updated successfully!",
                    MyTrailers,
                    MyGames,
                    GenreGames
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating user: {ex.Message}");
                return new JsonResult(new
                {
                    success = false,
                    message = "An error occurred while updating user",
                    error = ex.Message
                });
            }
        }

        [Authorize]
        public async Task<JsonResult> OnPostChangePasswordAsync([FromBody] PasswordChangeDTO request)
        {
            Console.WriteLine("OnPostChangePasswordAsync called.");
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            Console.WriteLine($"Changing password for UserId: {userId}");
            var success = await _userHomePageService.ChangePasswordAsync(request);

            if (success)
            {
                Console.WriteLine("Password changed successfully.");
            }
            else
            {
                Console.WriteLine("Failed to change password. Current password might be incorrect.");
            }

            return new JsonResult(new
            {
                success,
                message = success ? "Password changed successfully" : "Current password is incorrect"
            });

        }

        public List<string> GetAllVideoId()
        {
            return _userHomePageService.ExtractAllYouTubeVideoIds(MyTrailers);
        }



    }
}
