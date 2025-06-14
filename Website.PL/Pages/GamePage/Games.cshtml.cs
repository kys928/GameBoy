using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;
using Website.BLL.DTOs;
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
		//public string? ActivationCode { get; set; }
		public bool IsOwned { get; set; }
		public Games? Game { get; set; }
		private readonly GameManager _manager;
		private readonly IPurchaseService _purchaseService;
		//[TempData]
		public GameKeyDTO gameKeyInfo { get; set; }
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

				var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
				IsOwned = await _purchaseService.UserOwnsGameKeyAsync(userId, Id);

				if (IsOwned)
				{
					gameKeyInfo = await _purchaseService.GetGameKeyDtoAsync(userId, Id);
				}

				// Show thank you modal if this is a redirect after purchase
				if (TempData["ShowThankYouModal"] != null)
				{
					ViewData["ShowThankYouModal"] = true;

				}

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
				if (string.IsNullOrEmpty(userString))
				{
					ModelState.AddModelError("", "Not authenticated");
					return Page();
				}
				Console.WriteLine($"User string is: {userString}");

				Game = await _manager.GetGameByIdAsync(Id);

				if (Game == null)
				{

					return NotFound();
				}

				int userId = int.Parse(userString);
				var success = await _purchaseService.PurchaseGameAsync(userId, Id);

				if (success)
				{

					//Console.WriteLine($"Purchase successful! Your game key is: {_gameKey.ActivationCode}");

					gameKeyInfo = await _purchaseService.GetGameKeyDtoAsync(userId, Id);
					TempData["ShowThankYouModal"] = true;
					Console.WriteLine($"Thank you for your purchase! You now own this game");
					Game = await _manager.GetGameByIdAsync(Id);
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

