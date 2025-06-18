using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;
using Website.BLL.Managers;
using Website.BLL.Services.Homepage;
using Website.DAL.DataModel;
using Website.DAL.Models;

namespace Website.PL.Pages.HomePage
{
	public class HomePageModel : PageModel
	{
		public List<GameWithTitle> MyGames { get; set; }
		public List<GenreWithGames> GenreGames { get; set; }
		private readonly UserLoginManager _userLoginManager;

		[BindProperty]
		public RegistrationViewModel Registration { get; set; }
		[BindProperty]
		public LoginViewModel Login { get; set; }

		public List<string> MyTrailers { get; set; } = new List<string>();

		[TempData]
		public string? AlertMessage { get; set; }

		private readonly HomePageService _homePageService;


		public HomePageModel(HomePageService homePageService)
		{
			_homePageService = homePageService;

		}

		public async Task OnGet()
		{
			try
			{
				MyGames = await _homePageService.GetGamesByTitle();
				MyTrailers = await _homePageService.GetTrailersWithFallbackAsync();
				GenreGames = await _homePageService.GetGamesByGenreAsync();

				// Additional safety check (though already handled)
				if (MyTrailers == null || !MyTrailers.Any())
				{
					MyTrailers = new List<string> { "/Videos/ForHonor.mp4" };
				}
			}
			catch (Exception ex)
			{
				// Log error and ensure defaults are set
				Console.WriteLine($"Page load error: {ex.Message}");
				MyTrailers = new List<string> { "/Videos/ForHonor.mp4" };
			}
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
			Console.WriteLine("Fallback OnPostAsync hit!");
			return Page();
		}

		public async Task<IActionResult> OnPostLoginAsync()
		{
			Console.WriteLine("Logging in...");
			var user = await _homePageService.ValidateUserAsync(Login.Email, Login.Password);

			if (user == null)
			{
				ModelState.AddModelError(string.Empty, "Invalid email or password.");
				MyGames = await _homePageService.GetGamesByTitle();
				MyTrailers = await _homePageService.GetTrailersWithFallbackAsync();
				GenreGames = await _homePageService.GetGamesByGenreAsync();
				TempData["Error"] = "Invalid email or password. Please try again.";

				return RedirectToPage("/HomePage/HomePage");
			}
			Console.WriteLine($"{user.Name} succesfuly logged in!");

			var claims = new List<Claim>
			{
				new Claim(ClaimTypes.Name, user.Name ?? ""),
				new Claim(ClaimTypes.Email, user.Email),
				new Claim(ClaimTypes.NameIdentifier, user.Id.ToString())
			};

			// Create identity and principal
			var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
			var principal = new ClaimsPrincipal(identity);

			// Sign in the user

			await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);
			return RedirectToPage("/UserPage/UserHomePage");
		}

		public async Task<IActionResult> OnPostRegisterAsync()
		{
			Console.WriteLine($"Registration attempt for: {Registration?.Email ?? "NULL"}");

			if (!ModelState.IsValid)
			{
				Console.WriteLine("Model state is invalid.");

				foreach (var key in ModelState.Keys)
				{
					var errors = ModelState[key].Errors;
					foreach (var error in errors)
					{
						Console.WriteLine($"Key: {key}, Error: {error.ErrorMessage}");
					}
				}


				MyGames = await _homePageService.GetGamesByTitle();
				MyTrailers = await _homePageService.GetTrailersWithFallbackAsync();
				GenreGames = await _homePageService.GetGamesByGenreAsync();

				return Page();
			}
			var user = new User
			{
				Name = Registration.Name,
				Email = Registration.Email,
				Password = BCrypt.Net.BCrypt.HashPassword(Registration.Password)
			};

			TempData["Error"] = "Account created succesfully";
			await _homePageService.AddUserAsync(user);

			Console.WriteLine("New user succesfully created");
			return RedirectToPage("/HomePage/HomePage");
		}




	}
}
