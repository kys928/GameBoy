//using Microsoft.AspNetCore.Mvc;
//using Website.BLL.Managers;

//namespace Website.BLL.Controllers
//{
//	public class RegistrationController : Controller
//	{
//		private readonly UserLoginManager _userLoginManager;

//		public RegistrationController(UserLoginManager userLoginManager)
//		{
//			_userLoginManager = userLoginManager;
//		}

//		[HttpGet]

//		public IActionResult Register()
//		{
//			return View();
//		}
//		//[HttpPost]
//		//[ValidateAntiForgeryToken]
//		//public async Task<IActionResult> RegisterUser(RegistrationViewModel model)
//		//{
//		//	if (!ModelState.IsValid)
//		//	{
//		//		Console.WriteLine("Modal state is invalid");
//		//		var errors = ModelState.Values.SelectMany(v => v.Errors)
//		//									  .Select(e => e.ErrorMessage)
//		//									  .ToList();
//		//		return Json(new { success = false, errors });
//	}

//		//	if (await _userLoginManager.UserExistsAsync(model.Email))
//		//	{
//		//		return Json(new { success = false, errors = new[] { "User already exists." } });
//		//	}

//		//	User user = new()
//		//	{
//		//		Name = model.Name,
//		//		Email = model.Email,
//		//		Password = BCrypt.Net.BCrypt.HashPassword(model.Password)
//		//	};

//		//	await _userLoginManager.AddUserAsync(user);
//		//	Console.WriteLine($"User created!");
//		//	return Json(new { success = true });

//		//}

//	}
//}
