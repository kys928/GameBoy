using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;
using Website.DAL.Models;

// Simple DbContext
public class MyDbContext : DbContext
{
	public DbSet<GameKey> GameKey { get; set; }

	protected override void OnConfiguring(DbContextOptionsBuilder options)
		=> options.UseMySql("Server=localhost;Database=individualProject;User=root;Password=p7js9q7kxc",
			new MySqlServerVersion(new Version(8, 0, 33)));
}

class Program
{
	static void Main()
	{
		Console.WriteLine("Game Key Generator - Simple Mode");

		using var db = new MyDbContext();
		db.Database.EnsureCreated();

		Console.Write("How many keys to generate? ");
		int count = int.Parse(Console.ReadLine() ?? "10000");

		Console.Write("Max Game ID? ");
		int maxGameId = int.Parse(Console.ReadLine() ?? "1000");

		var keys = Enumerable.Range(0, count).Select(_ => new GameKey
		{
			ActivationCode = GenerateKey(),
			GameId = Random.Shared.Next(1, maxGameId + 1),
			PurchaseDate = null,
			TransactionHash = null,
			UserId = null
		}).ToList();

		db.GameKey.AddRange(keys);
		db.SaveChanges();

		Console.WriteLine($"Done! Inserted {count} keys.");
	}

	static string GenerateKey()
	{
		using var sha256 = SHA256.Create();
		var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(Guid.NewGuid().ToString()));
		var hexString = string.Concat(bytes.Select(b => b.ToString("X2")));
		return hexString.Substring(0, 32); // Take first 32 chars
	}
}