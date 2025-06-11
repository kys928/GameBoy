//using Microsoft.AspNetCore.Authentication;
//using Microsoft.AspNetCore.Authentication.Cookies;
//using Microsoft.AspNetCore.Mvc;
//using System.Security.Claims;
//using Website.BLL.Managers;

//namespace Website.BLL.Controllers
//{
//	[Route("Login")]
//	public class LoginController : Controller
//	{
//		private readonly UserLoginManager _userLoginManager;

//		public LoginController(UserLoginManager userLoginManager)
//		{
//			_userLoginManager = userLoginManager;
//		}

//		[HttpPost("Authenticate")]
//		public async Task<IActionResult> Authenticate(string email, string password)
//		{
//			var user = await _userLoginManager.GetUserByEmailAsync(email);
//			if (user == null || !BCrypt.Net.BCrypt.Verify(password, user.Password))
//			{
//				// Invalid credentials
//				return RedirectToPage("/LoginFailed"); // Or show a message
//			}

//			var claims = new List<Claim>
//			{
//				new Claim(ClaimTypes.Name, user.Name ?? ""),
//				new Claim(ClaimTypes.Email, user.Email),
//				new Claim(ClaimTypes.NameIdentifier, user.Id.ToString())
//			};

//			var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
//			var principal = new ClaimsPrincipal(identity);

//			await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

//			return RedirectToPage("/UserPage/UserHomePage");
//		}
//	}
//}
