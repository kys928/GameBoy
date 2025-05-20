using Website.DAL;
using Website.DAL.Models;

namespace Website.BLL
{
	public class SearchService
	{
		private readonly IDataRepository _repository;

		public SearchService(IDataRepository repository)
		{
			_repository = repository;
		}

		public async Task<List<SearchedGamesDTO>?> SearchGamesAsync(string searched)
		{
			var games = await _repository.GetSearchedGames();

			var searchedGames = games
				.Where(game => game.Title.Contains(searched, StringComparison.OrdinalIgnoreCase))
				.ToList();

			return searchedGames;
		}
	}
}
