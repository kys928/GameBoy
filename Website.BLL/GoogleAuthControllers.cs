using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Website.DAL.Models;


namespace Website.DAL
{

	[Route("GoogleAuth")]
	public class GoogleAuthController : Controller
	{
		private readonly UserLoginManager _userManager;

		public GoogleAuthController(UserLoginManager userManager)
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
			await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
			return RedirectToPage("/HomePage");
		}

		[HttpGet("GoogleResponse")]
		public async Task<IActionResult> GoogleResponse()
		{
			var result = await HttpContext.AuthenticateAsync(GoogleDefaults.AuthenticationScheme);


			if (result?.Principal == null)
			{
				return RedirectToAction("Index", "Home");
			}


			var claims = result.Principal.Identities.FirstOrDefault()?.Claims.ToDictionary(c => c.Type, c => c.Value);
			var CookieClaims = result.Principal.Identities.FirstOrDefault()?.Claims;
			if (claims == null) return RedirectToAction("Index", "Home");
			if (CookieClaims == null) return RedirectToAction("Index", "Home");
			var user = new User
			(
				claims.ContainsKey("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name") ? claims["http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name"] : string.Empty,
				claims.ContainsKey("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress") ? claims["http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress"] : string.Empty
			);

			await _userManager.AddUserAsync(user);

			var claimsIdentity = new ClaimsIdentity(CookieClaims, CookieAuthenticationDefaults.AuthenticationScheme);
			var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);

			await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, claimsPrincipal);

			return RedirectToPage("/UserHomePage");
		}
	}
}
