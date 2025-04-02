using Microsoft.EntityFrameworkCore;
using Website.DAL.Models;


namespace Website.DAL
{
	public class MyDbContext : DbContext
	{
		public MyDbContext(DbContextOptions<MyDbContext> options) : base(options)
		{

		}
		public DbSet<Games> Games { get; set; }

		public DbSet<User> Users { get; set; }

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			modelBuilder.Entity<Games>().HasKey(g => g.GameID);

			//modelBuilder.Entity<User>().HasKey(u => u.Id);

			//modelBuilder.Entity<User>().HasConstructorBinding(typeof(User).GetConstructor([typeof(string), typeof(string), typeof(string)])!);
		}
	}
}
