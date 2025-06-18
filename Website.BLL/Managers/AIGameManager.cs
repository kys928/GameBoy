using System.Text.RegularExpressions;
using Website.DAL.AIGameRepo;
using Website.DAL.DataModel;

namespace Website.BLL.Managers
{
	public class AIGameManager : IAIGameManager
	{

		private readonly IAIGameRepository _aIGameRepository;


		public AIGameManager(IAIGameRepository aIGameRepository)
		{
			_aIGameRepository = aIGameRepository;
		}

		public async Task<List<GameWithTitle>> GetGamesByTitle(List<string> titles)
		{
			var predictedGames = new List<GameWithTitle>();
			var games = await _aIGameRepository.GetGamesByTitleAsync();


			if (titles != null && titles.Count > 0)
			{

				var normalizedTitles = titles
					.Where(t => !string.IsNullOrWhiteSpace(t))
					.Select(t => Normalize(t.Replace('_', ' ').Replace("’", "")))
					.ToHashSet();



				predictedGames = games
					.Where(g => !string.IsNullOrEmpty(g.Image) &&
						normalizedTitles.Contains(Normalize(g.Title)))
					.ToList();

				return predictedGames;
			}
			return predictedGames;
		}

		private string Normalize(string title)
		{
			if (string.IsNullOrWhiteSpace(title))
				return string.Empty;

			// Replace special characters with space or remove them
			var cleaned = Regex.Replace(title, @"[^a-zA-Z0-9\s]", ""); // remove : . ! ? ’ etc.

			// Normalize Roman numerals to uppercase
			var romanNormalized = Regex.Replace(cleaned, @"\b(i|ii|iii|iv|v|vi|vii|viii|ix|x)\b", m => m.Value.ToUpper(), RegexOptions.IgnoreCase);

			return romanNormalized.ToLower().Trim();
		}

		public async Task RecordSuccessfulSearch(int userId, int gameId)
		{
			await _aIGameRepository.AddSearchedGameAsync(userId, gameId);
		}


		public async Task<List<GameWithTitle>> GetUserSearchHistory(int userId)
		{
			return await _aIGameRepository.GetUserSearchedGamesAsync(userId);
		}

	}
}
