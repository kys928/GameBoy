using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.RegularExpressions;
using Website.DAL;

namespace Website.PL.Pages
{
	public class GamesModel : PageModel
	{
		[BindProperty(SupportsGet = true)]
		public int Id { get; set; }
		public Website.DAL.Models.Games Game { get; set; }

		private readonly IDataRepository _repository;
		public GamesModel(IDataRepository repository)
		{
			_repository = repository;
		}

		public async Task<IActionResult> OnGetAsync()
		{
			if (Id == 0)
				return NotFound();

			Game = await _repository.GetGameByIdAsync(Id);

			if (Game == null)
				return NotFound();

			return Page();
		}

		public string GetYouTubeVideoId(string url)
		{

			var match = Regex.Match(url, @"(?:youtube\.com\/(?:.*v=|.*\/v\/|.*embed\/)|youtu\.be\/)([^&\n?#]+)");
			if (match.Success)
			{
				return match.Groups[1].Value;
			}
			else
			{
				Console.WriteLine("Invalid YouTube URL: " + url);
				return string.Empty;
			}
		}
	}
}
