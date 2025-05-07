using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Website.BLL;
using Website.DAL.Models;

namespace Website.PL.Pages
{
	public class GamesModel : PageModel
	{
		[BindProperty(SupportsGet = true)]
		public int Id { get; set; }
		public Games Game { get; set; }
		private readonly GameManager _manager;

		public GamesModel(GameManager manager)
		{
			_manager = manager;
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
