using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Website.DAL;
using Website.DAL.Models;

namespace Website.PL.Pages
{
	[Route("ByGenre/{Genre}")]
	public class ByGenreModel : PageModel
	{
		private readonly IDataRepository _repository;

		public ByGenreModel(IDataRepository repository)
		{
			_repository = repository;
		}

		public string Genre { get; set; }
		public List<GameWithGenreDTO> Games { get; set; }
		public List<string> pageTrailers { get; set; }

		public async Task<IActionResult> OnGetAsync(string genre)
		{
			if (string.IsNullOrWhiteSpace(genre))
			{
				return NotFound();
			}

			var gamesInGenre = await _repository.GetGamesByGenreAsync();

			var selectedGenreGames = gamesInGenre
				.Where(g => g.Genre != null && g.Genre.Equals(genre, StringComparison.OrdinalIgnoreCase))
				.SelectMany(g => g.Games)  // Flatten the list to retrieve all games for the genre
				.Take(30).ToList();

			if (selectedGenreGames == null)
			{
				return NotFound();
			}

			Genre = genre;
			Games = selectedGenreGames;
			return Page();
		}



	}
}
