using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Website.Pages
{
	public class HomePageModel : PageModel
	{
		public List<string> MyGames { get; set; }
		public Dictionary<string, string> Genres { get; set; }

		public void OnGet()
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
		}
	}
}
