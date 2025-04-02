using Microsoft.AspNetCore.Mvc;
using Website.DAL;
using Website.DAL.Models;

namespace Website.BLL
{
	public class Registration : Controller
	{
		private readonly UserLoginManager _userLoginManager;

		public Registration(UserLoginManager userLoginManager)
		{
			_userLoginManager = userLoginManager;
		}

		public async Task<bool> RegisterUser(string name, string email, string password)
		{
			try
			{
				User user = new()
				{
					Name = name,
					Email = email,
					Password = BCrypt.Net.BCrypt.HashPassword(password) // Ensure this is correct
				};

				await _userLoginManager.AddUserAsync(user);
				Console.WriteLine("User  added: " + user.Email);
				return true;
			}
			catch (Exception ex)
			{
				Console.WriteLine("Error during registration: " + ex.Message);
				return false;
			}

		}

	}
}
