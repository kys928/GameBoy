using System.ComponentModel.DataAnnotations;

namespace Website.DAL.Models
{
	public class User
	{
		[Key]
		public int Id { get; set; }
		[Required]
		public string Name { get; set; }
		[Required, EmailAddress]
		public string Email { get; set; }
		public string? Password { get; set; }

		public ICollection<GameKey> OwnedKeys { get; set; }
		public ICollection<SearchedGame> SearchedGames { get; set; }


		public User() { }


		public User(string name, string email)
		{
			Name = name;
			Email = email;
		}

		public User(string name, string email, string password)
		{
			Name = name;
			Email = email;
			Password = password;
		}
	}
}
