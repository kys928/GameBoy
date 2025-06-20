using System.ComponentModel.DataAnnotations;

namespace Website.PL.ViewModels
{
	public class RegistrationViewModel
	{
		[Required]
		public required string Name { get; set; }

		[Required, EmailAddress]
		public required string Email { get; set; }
		[Required]
		public required string Password { get; set; }
	}
}
