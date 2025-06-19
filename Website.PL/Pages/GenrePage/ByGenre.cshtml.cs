using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Website.BLL.Services.Genre;
using Website.DAL.DataModel;

namespace Website.PL.Pages.GenrePage
{
	[Authorize]
	[Route("ByGenre/{Genre}")]
	public class ByGenreModel : PageModel
	{
		private readonly IByGenreService _byGenreService;

		public ByGenreModel(IByGenreService byGenreService)
		{
			_byGenreService = byGenreService;
		}

		public string? Genre { get; set; }
		public List<GameWithGenre>? Games { get; set; }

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
