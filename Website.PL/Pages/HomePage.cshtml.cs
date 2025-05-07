using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using Website.BLL;
using Website.DAL.Models;

namespace Website.PL.Pages
{
	public class HomePageModel : PageModel
	{
		public List<GameWithTitleModel> MyGames { get; set; }
		public List<GenreWithGamesModel> GenreGames { get; set; }

		[Required]
		[BindProperty]
		public string Name { get; set; }

		[Required]
		[BindProperty]
		public string Email { get; set; }

		[Required]
		[BindProperty]
		public string Password { get; set; }

		public List<string> MyTrailers { get; set; } = new List<string>();

		private readonly HomePageService _homePageService;

		public HomePageModel(HomePageService homePageService)
		{
			_homePageService = homePageService;
		}

		public virtual async Task OnGet()
		{
			MyGames = await _homePageService.GetGamesByTitle();
			MyTrailers = await _homePageService.GetTrailersWithFallbackAsync();
			GenreGames = await _homePageService.GetGamesByGenreAsync();
		}

		public string GetYouTubeVideoId(string url)
		{
			return _homePageService.GetYouTubeVideoId(url);
		}

		public List<string> GetAllVideoId()
		{
			return _homePageService.ExtractAllYouTubeVideoIds(MyTrailers);
		}

		public async Task<IActionResult> OnPostAsync()
		{
			var success = await _homePageService.RegisterUserAsync(Name, Email, Password);
			if (success)
			{
				Console.WriteLine("Registration successful for: " + Name);
				return RedirectToPage("/UserHomePage");
			}

			ModelState.AddModelError("", "User already exists");
			return Page();
		}
	}
}
