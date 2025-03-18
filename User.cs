namespace Website
{
	public class User
	{
		public int Id { get; set; }
		public string Name { get; set; }
		public string eMail { get; set; }
		public string? Password { get; set; }

		public User(string name, string email)
		{
			Name = name;
			eMail = email;
		}

		public User(string name, string email, string password)
		{
			Name = name;
			eMail = email;
			Password = password;
		}
	}
}
