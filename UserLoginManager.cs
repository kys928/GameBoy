using MySql.Data.MySqlClient;

namespace Website
{
	public class UserLoginManager
	{
		private const string HOSTNAME = "localhost";
		private const int PORT = 3304;
		private const string userName = "root";
		private const string password = "p7js9q7kxc";
		private const string DBNAME = "individualProject";
		private MySqlConnection conn;

		public UserLoginManager()
		{
			conn = new MySqlConnection($"Server={HOSTNAME};Database={DBNAME};User ID={userName};Password={password}");
		}

		public bool AddUser(User user)
		{
			if (user.Name != null && user.eMail != null && user.Password == null)
			{
				if (conn.State == System.Data.ConnectionState.Open)
				{
					conn.Close();
				}
				conn.Open();

				string sql = "INSERT INTO Users(Name, eMail) VALUES(@Name, @eMail)";
				MySqlCommand cmd = new MySqlCommand(sql, conn);
				cmd.Parameters.AddWithValue("@Name", user.Name);
				cmd.Parameters.AddWithValue("@eMail", user.eMail);


				cmd.ExecuteNonQuery();
				conn.Close();
				return true;
			}
			else if (user.Name != null && user.eMail != null && user.Password != null)
			{
				if (conn.State == System.Data.ConnectionState.Open)
				{
					conn.Close();
				}
				conn.Open();

				string sql = "INSERT INTO Users(Name, eMail, Password) VALUES(@Name, @eMail, @Password)";
				MySqlCommand cmd = new MySqlCommand(sql, conn);
				cmd.Parameters.AddWithValue("@Name", user.Name);
				cmd.Parameters.AddWithValue("@eMail", user.eMail);
				cmd.Parameters.AddWithValue("@Password", user.Password);

				cmd.ExecuteNonQuery();
				conn.Close();
				return true;
			}
			return false;
		}

		public bool UserExists(User user)
		{

			if (conn.State == System.Data.ConnectionState.Open)
			{
				conn.Close();
			}
			conn.Open();

			string sql = "SELECT COUNT(*) FROM Users WHERE eMail = @eMail";
			MySqlCommand cmd = new MySqlCommand(sql, conn);
			//cmd.Parameters.AddWithValue("@Name", user.Name);
			cmd.Parameters.AddWithValue("@eMail", user.eMail);
			int userCount = Convert.ToInt32(cmd.ExecuteScalar());
			conn.Close();
			return userCount > 0;


		}
	}
}


