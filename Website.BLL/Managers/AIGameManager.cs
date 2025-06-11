using Website.DAL.DataModel;
using Website.DAL.DataRepo;

namespace Website.BLL.Managers
{
    public class AIGameManager
    {
        private readonly IDataRepository _repository;

        public AIGameManager(IDataRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<GameWithTitle>> GetGamesByTitle(List<string> titles)
        {
            var predictedGames = new List<GameWithTitle>();
            var games = await _repository.GetGamesByTitleAsync();


            if (titles != null && titles.Count > 0)
            {

                var normalizedTitles = titles
                    .Where(t => !string.IsNullOrWhiteSpace(t))
                    .Select(t => Normalize(t.Replace('_', ' ')))
                    .ToHashSet();



                predictedGames = games
                    .Where(g => !string.IsNullOrEmpty(g.Image) &&
                        normalizedTitles.Contains(Normalize(g.Title)))
                    .ToList();

                return predictedGames;
            }
            return predictedGames;
        }

        private string Normalize(string input)
        {
            return string.Join(" ", input
                .Trim()
                .ToLowerInvariant()
                .Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries));
        }
    }
}
