using Website.DAL.DataModel;
using Website.DAL.DataRepo;

namespace Website.BLL.Services.Search
{
    public class SearchService
    {
        private readonly IDataRepository _repository;

        public SearchService(IDataRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<SearchedGames>?> SearchGamesAsync(string searched)
        {
            var games = await _repository.GetSearchedGames();

            var searchedGames = games
                .Where(game => game.Title.Contains(searched, StringComparison.OrdinalIgnoreCase))
                .ToList();

            return searchedGames;
        }
    }
}
