using System.Text.RegularExpressions;
using Website.DAL.DataRepo;
using Website.DAL.Models;

namespace Website.BLL.Managers
{
	public class GameManager
	{
		private readonly IDataRepository _repository;
		public GameManager(IDataRepository dataRepository)
		{
			_repository = dataRepository;

		}

		public async Task<Games> GetGameByIdAsync(int Id)
		{
			if (Id == 0)
			{
				Console.WriteLine($"Game Id is {Id}");
				return null;
			}

			var game = await _repository.GetGameByIdAsync(Id);
			Console.WriteLine($"Found Game is:  {game.Title}");

			if (game == null)
			{
				Console.WriteLine($"Unfound Game is: {game}");
				return null;
			}
			return game;
		}

		public string? GetYouTubeVideoId(string url)
		{

			var match = Regex.Match(url, @"(?:youtube\.com\/(?:.*v=|.*\/v\/|.*embed\/)|youtu\.be\/)([^&\n?#]+)");
			if (match.Success)
			{
				return match.Groups[1].Value;
			}
			else
			{
				Console.WriteLine("Invalid YouTube URL: " + url);
				return null;
			}
		}
	}
}
