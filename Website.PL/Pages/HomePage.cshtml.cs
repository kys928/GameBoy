using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.RegularExpressions;
using Website.BLL;
using Website.DAL;
using Website.DAL.Models;

namespace Website.PL.Pages
{
	public class HomePageModel : PageModel
	{
		public List<GameWithRatingDTO> MyGames { get; set; }
		public List<GenreWithGamesDTO> GenreGames { get; set; }

		[BindProperty]
		public string Name { get; set; }

		[BindProperty]
		public string Email { get; set; }

		[BindProperty]
		public string Password { get; set; }

		public List<string> MyTrailers { get; set; } = new List<string>();

		private readonly IDataRepository _repository;
		private readonly Registration _registration;

		public HomePageModel(IDataRepository repository, Registration registration)
		{
			_repository = repository;
			_registration = registration;

		}

		public async Task OnGet()
		{
			var gamesWithRatings = await _repository.GetGamesWithRatingsAsync();

			// Order by rating in descending order and take the top 10
			var topGames = gamesWithRatings.OrderByDescending(g => g.Rating).Take(10).ToList();

			// Extract the images from the top games
			MyGames = topGames;





			MyTrailers = await _repository.GetGameMoviesAsync();

			// Ensure that the URLs are comma-separated and then split
			//if (MyTrailers != null && MyTrailers.Any())
			//{
			//	MyTrailers = MyTrailers
			//		.SelectMany(trailer => trailer.Split(',').Select(url => url.Trim()))
			//		.ToList();
			//}

			if (MyTrailers == null || !MyTrailers.Any())
			{
				MyTrailers = new List<string>
				{
					"/Videos/ForHonor.mp4"
				};
			}

			//GenresWithGames = await _repository.GetGamesByGenreAsync();
			//Console.WriteLine(GenresWithGames);

			GenreGames = await _repository.GetGamesByGenreAsync();
			//foreach (var trailer in MyTrailers)
			//{
			//	var videoId = GetYouTubeVideoId(trailer);
			//	Console.WriteLine($"Extracted Video ID: {videoId}");
			//}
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

		public List<string> GetAllVideoId()
		{
			List<string> allVideoID = new List<string>();
			for (int i = 0; i < MyTrailers.Count; i++)
			{

				var videoId = GetYouTubeVideoId(MyTrailers[i]);
				allVideoID.Add(videoId);


			}
			return allVideoID;
		}

		public async Task<IActionResult> OnPostAsync()
		{


			var success = await _registration.RegisterUser(Name, Email, Password);
			if (success)
			{
				Console.WriteLine("Registration successful for: " + Name);
				return RedirectToPage("/UserHomePage");
			}

			else
			{
				ModelState.AddModelError("", "User already exists");
				return Page();
			}


		}


	}
}
