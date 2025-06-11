using Website.DAL.DataModel;
using Website.DAL.DataRepo;

namespace Website.BLL.Services.Genre
{
    public class ByGenreService
    {
        private readonly IDataRepository _repository;
        public ByGenreService(IDataRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<GameWithGenre>> GetGamesByGenreAsync(string genre)
        {
            if (string.IsNullOrWhiteSpace(genre))
            {
                return null;
            }

            var gamesInGenre = await _repository.GetGamesByGenreAsync();

            var selectedGenreGames = gamesInGenre
                .Where(g => g.Genre != null && g.Genre.Equals(genre, StringComparison.OrdinalIgnoreCase))
                .SelectMany(g => g.Games)  // Flatten the list to retrieve all games for the genre
                .Take(30).ToList();

            if (selectedGenreGames == null)
            {
                return null;
            }
            return selectedGenreGames;
        }
    }
}
