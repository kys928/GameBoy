using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Website.DAL.MyDbContexts;

public class MyDbContextFactory : IDesignTimeDbContextFactory<MyDbContext>
{
	public MyDbContext CreateDbContext(string[] args)
	{
		var optionsBuilder = new DbContextOptionsBuilder<MyDbContext>();

		var connectionString = "Server=localhost;Database=individualProject;User ID=root;Password=p7js9q7kxc";

		optionsBuilder.UseMySql(
			connectionString,
			new MySqlServerVersion(new Version(8, 0, 36))
		);

		return new MyDbContext(optionsBuilder.Options);
	}
}
