using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Website.BLL.Managers;
using Website.DAL.Models;


namespace Website.BLL.Controllers
{

	[Route("GoogleAuth")]
	public class GoogleAuthController : Controller
	{
		private readonly IUserLoginManager _userManager;

		public GoogleAuthController(IUserLoginManager userManager)
		{
			_userManager = userManager;
		}

		[HttpGet("Login")]
		public IActionResult Login()
		{
			var properties = new AuthenticationProperties { RedirectUri = Url.Action("GoogleResponse", "GoogleAuth", null, Request.Scheme) };
			return Challenge(properties, GoogleDefaults.AuthenticationScheme);
		}

		[HttpGet("Logout")]
		public async Task<IActionResult> Logout()
		{
			var sessionIdBefore = HttpContext.Session.Id;
			var firstLoadValue = HttpContext.Session.GetInt32("FirstLoad");

			Console.WriteLine($"Before logout - Session ID: {sessionIdBefore}");
			Console.WriteLine($"FirstLoad value before clear: {firstLoadValue}");

			// Clear authentication
			await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

			// Clear session data
			HttpContext.Session.Clear();

			// Expire the session cookie
			Response.Cookies.Delete(".AspNetCore.Session", new CookieOptions
			{
				Secure = true,
				HttpOnly = true,
				SameSite = SameSiteMode.Lax
			});
			TempData.Clear();
			Console.WriteLine($"FirstLoad value after clear: {firstLoadValue}");
			Console.WriteLine("Successfully logged out and cleared session");

			return RedirectToPage("/HomePage/HomePage");
		}


		[HttpGet("GoogleResponse")]
		public async Task<IActionResult> GoogleResponse()
		{
			var result = await HttpContext.AuthenticateAsync(GoogleDefaults.AuthenticationScheme);

			if (result?.Principal == null)
				return RedirectToAction("Index", "Home");

			var claims = result.Principal.Identities.FirstOrDefault()?.Claims.ToDictionary(c => c.Type, c => c.Value);
			if (claims == null || !claims.TryGetValue(ClaimTypes.Email, out var email))
				return RedirectToAction("Index", "Home");

			// Add or get user
			var user = new User(
				claims.ContainsKey(ClaimTypes.Name) ? claims[ClaimTypes.Name] : string.Empty,
				email
			);
			await _userManager.AddUserAsync(user);

			// Get the internal user ID from the database
			var existingUser = await _userManager.GetUserByEmailAsync(email);
			if (existingUser == null)
				return RedirectToAction("Index", "Home"); // Failsafe

			// Build a new identity with your own claims
			var customClaims = new List<Claim>
			{
				new Claim(ClaimTypes.Name, existingUser.Name ?? ""),
				new Claim(ClaimTypes.Email, existingUser.Email),
				new Claim(ClaimTypes.NameIdentifier, existingUser.Id.ToString())
			};

			var claimsIdentity = new ClaimsIdentity(customClaims, CookieAuthenticationDefaults.AuthenticationScheme);
			var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);

			await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, claimsPrincipal);

			return RedirectToPage("/UserPage/UserHomePage");
		}


	}
}
