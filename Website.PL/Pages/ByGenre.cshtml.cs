using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Website.BLL;
using Website.DAL.Models;

namespace Website.PL.Pages
{
	[Route("ByGenre/{Genre}")]
	public class ByGenreModel : PageModel
	{
		private readonly ByGenreService _byGenreService;

		public ByGenreModel(ByGenreService byGenreService)
		{
			_byGenreService = byGenreService;
		}

		public string? Genre { get; set; }
		public List<GameWithGenreModel>? Games { get; set; }

		public async Task<IActionResult> OnGetAsync(string genre)
		{
			if (string.IsNullOrWhiteSpace(genre))
			{
				return NotFound();
			}
			Genre = genre;
			Games = await _byGenreService.GetGamesByGenreAsync(genre);
			if (Games == null)
			{
				return NotFound();
			}
			return Page();
		}



	}
}
