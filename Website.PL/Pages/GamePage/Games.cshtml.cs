using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Website.BLL.Managers;
using Website.DAL.Models;

namespace Website.PL.Pages.GamePage
{
	[Authorize]
	public class GamesModel : PageModel
	{
		[BindProperty(SupportsGet = true)]
		public int Id { get; set; }
		public Games Game { get; set; }
		private readonly GameManager _manager;
		private readonly IPurchaseService _purchaseService;

		public GamesModel(GameManager manager, IPurchaseService purchaseService)
		{
			_manager = manager;
			_purchaseService = purchaseService;
		}

		public async Task<IActionResult> OnGetAsync()
		{
			Game = await _manager.GetGameByIdAsync(Id);

			if (Game == null)
			{
				return NotFound();
			}
			return Page();
		}


		public async Task<IActionResult> OnPostPurchaseAsync(int gameId)
		{


			var userString = User.FindFirst("UserId")?.Value;

			if (string.IsNullOrEmpty(userString))
			{
				TempData["Error"] = "You must be logged in to make a purchase.";
				return RedirectToPage("/Login");
			}

			int userId = int.Parse(userString);
			var success = await _purchaseService.PurchaseGameAsync(userId, gameId);

			if (success)
				TempData["Message"] = "Purchase successful!";
			else
				TempData["Error"] = "Purchase failed.";

			return RedirectToPage();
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
