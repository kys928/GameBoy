using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.RegularExpressions;
using Website.BLL;
using Website.DAL;

namespace Website.Pages
{
	public class HomePageModel : PageModel
	{
		public List<string> MyGames { get; set; }
		public Dictionary<string, string> Genres { get; set; }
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
			MyGames = new List<string>
			{
				"AmongUs.jpg",
				"Frtnt.jpg",
				"Ghostrunner2.jpg",
				"rdr2.jpg",
				"minecraft.jpg",
				"ApexLegends.jpg",
				"Forza.jpg",
				"FreeFire.jpg",
				"Genshin.jpg",
				"GoW.webp",
				"Roblox.jpg",
				"Terraria.jpg"
			};

			Genres = new Dictionary<string, string>
			{
					{ "Adventure", "eldenbing.jpg" },
					{ "Horror", "Res4.webp" },
					{ "RPG", "Witcher3.jpg" },
					{ "Shooter", "gta5.jpg" },
					{ "Fighting", "tekken8.jpg" },
					{ "Racing ", "forzHor.jpg"}
			};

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
				return RedirectToPage("/HomePage");
			}

			else
			{
				ModelState.AddModelError("", "User already exists");
				return Page();
			}


		}


	}
}
