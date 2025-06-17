using System.ComponentModel.DataAnnotations;

namespace Website.BLL.DTOs
{
	public class UserDTO
	{
		[Required]
		public int UserId { get; set; }
		[Required]
		public string? Name { get; set; }
		[Required]
		public string Email { get; set; }
		public string? Password { get; set; } // Nullable for Google users

		public bool IsOAuthUser => string.IsNullOrEmpty(Password);
		public string AuthMethod => IsOAuthUser ? "Google" : "Email/Password";
	}
}
