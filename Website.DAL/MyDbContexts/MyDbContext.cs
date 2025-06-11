using Microsoft.EntityFrameworkCore;
using Website.DAL.Models;


namespace Website.DAL.MyDbContexts
{
    public class MyDbContext : DbContext
    {
        public MyDbContext(DbContextOptions<MyDbContext> options) : base(options)
        {

        }
        public DbSet<Games> Games { get; set; }

        public DbSet<User> Users { get; set; }

        public DbSet<GameKey> GameKey { get; set; }
        public DbSet<SearchedGame> SearchedGames { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Games>().HasKey(g => g.GameID);

            //modelBuilder.Entity<User>().HasKey(u => u.Id);			
            //modelBuilder.Entity<User>().HasConstructorBinding(typeof(User).GetConstructor([typeof(string), typeof(string), typeof(string)])!);

            modelBuilder.Entity<GameKey>()
                 .HasOne(k => k.Game)
                 .WithMany(g => g.Keys)
                 .HasForeignKey(k => k.GameId);

            modelBuilder.Entity<GameKey>()
                .HasOne(k => k.User)
                .WithMany(u => u.OwnedKeys)
                .HasForeignKey(k => k.UserId);

        }
    }
}
