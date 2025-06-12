using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;
using Website.BLL.Managers;
using Website.DAL.Models;

namespace Website.PL.Pages.GamePage
{
	[Authorize]
	public class GamesModel : PageModel
	{
		[BindProperty(SupportsGet = true)]
		public int Id { get; set; }
		//[TempData]
		//public string? SuccessMessage { get; set; }
		public Games? Game { get; set; }
		private readonly GameManager _manager;
		private readonly IPurchaseService _purchaseService;
		public GameKey _gameKey { get; set; }
		public string? GameKey { get; set; }

		public GamesModel(GameManager manager, IPurchaseService purchaseService)
		{
			_manager = manager;
			_purchaseService = purchaseService;
		}

		public async Task<IActionResult> OnGetAsync(bool? success, string _gameKey)
		{
			try
			{
				if (Id <= 0)
				{
					return RedirectToPage("/Error", new { message = "Invalid game ID" });
				}
				Console.WriteLine($"Game Id OnGet is: {Id}");
				Game = await _manager.GetGameByIdAsync(Id);
				Console.WriteLine($"Game title OnGet is: {Game.Title}");
				if (Game == null)
				{

					return NotFound();
				}

				//if (!string.IsNullOrEmpty(SuccessMessage))
				//{
				//	ViewData["SuccessMessage"] = SuccessMessage;
				//}

				return Page();


			}
			catch (Exception ex)
			{
				// Log the error
				Console.WriteLine($"Error loading game: {ex.Message}");
				return StatusCode(500, "An error occurred while loading the game");
			}
		}

		[ValidateAntiForgeryToken]
		public async Task<IActionResult> OnPostPurchaseAsync()
		{
			Console.WriteLine("Im in on post rn!");
			try
			{
				var userString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
				Console.WriteLine($"User string is: {userString}");
				if (string.IsNullOrEmpty(userString))
				{
					ModelState.AddModelError("", "Not authenticated");
					Game = await _manager.GetGameByIdAsync(Id);
					return Page();
				}

				int userId = int.Parse(userString);
				var success = await _purchaseService.PurchaseGameAsync(userId, Id);

				if (success)
				{
					var gameKey = Guid.NewGuid().ToString();
					Console.WriteLine($"Purchase successful! Your game key is: {gameKey}");
					//SuccessMessage = $"Purchase successful! Your game key is: {gameKey}";
					GameKey = gameKey.ToString();
					Console.WriteLine($"Thank you for your purchase! You now own this game");
					return RedirectToPage("/GamePage/Games", new { Id });
				}

				ModelState.AddModelError("", "Purchase failed");
				Game = await _manager.GetGameByIdAsync(Id);
				return Page();
			}
			catch (Exception ex)
			{
				Console.WriteLine($"Error in OnPostPurchaseAsync: {ex.Message}");
				ModelState.AddModelError("", ex.Message);
				Game = await _manager.GetGameByIdAsync(Id);
				return Page();
			}
		}




		public string? GetYouTubeVideoId(string url)
		{
			if (string.IsNullOrEmpty(url))
			{
				return null;
			}

			return _manager.GetYouTubeVideoId(url);
		}

	}
}

