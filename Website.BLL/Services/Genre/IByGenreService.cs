using Website.DAL.DataModel;

namespace Website.BLL.Services.Genre
{
	public interface IByGenreService
	{
		Task<List<GameWithGenre>> GetGamesByGenreAsync(string genre);
	}
}
