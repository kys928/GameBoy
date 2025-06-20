using System.ComponentModel.DataAnnotations;

namespace Website.PL.ViewModels
{
    public class LoginViewModel
    {

        [Required, EmailAddress]
        public required string Email { get; set; }
        [Required, DataType(DataType.Password)]
        public required string Password { get; set; }
    }
}
