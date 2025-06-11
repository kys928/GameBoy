using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;
using Website.DAL.DataModel;
using Website.DAL.Models;

namespace Website.DAL.DataRepo
{
    public class DataRepository : IDataRepository
    {
        private readonly MyDbContexts.MyDbContext _context;

        public DataRepository(MyDbContexts.MyDbContext context)
        {
            _context = context;
        }

        public async Task<Games> GetGameByIdAsync(int id)
        {
            return await _context.Games.Where(g => g.GameID == id).FirstOrDefaultAsync();
        }



        public async Task<List<int>> GetGameIDAsync()
        {
            return await _context.Games.Select(g => g.GameID).ToListAsync();
        }

        public async Task<List<string>> GetGameTitlesAsync()
        {
            return await _context.Games.Select(g => g.Title).ToListAsync();

        }

        public async Task<List<double?>> GetGameRatingsAsync()
        {
            return await _context.Games.Select(g => g.Rating).ToListAsync();
        }

        public async Task<List<GameWithRating>> GetGamesWithRatingsAsync()
        {
            return await _context.Games
                .Where(g => g.Movies != null)
                .Select(g => new GameWithRating
                {
                    Id = g.GameID,
                    Image = g.Image ?? "eldenbing.jpg",
                    Rating = g.Rating ?? 0.0,
                    Movie = g.Movies
                }).ToListAsync();
        }

        public async Task<List<GameWithTitle>> GetGamesByTitleAsync()
        {
            return await _context.Games
                .Where(g => !string.IsNullOrEmpty(g.Title) && !string.IsNullOrEmpty(g.Image))
                .Select(g => new GameWithTitle
                {
                    Id = g.GameID,
                    Image = g.Image,
                    Title = g.Title,
                }).ToListAsync();
        }

        public async Task<List<SearchedGames>> GetSearchedGames()
        {
            var games = await _context.Games
                .Where(g => g.Rating != null && !string.IsNullOrEmpty(g.Image))
                .Select(g => new SearchedGames
                {
                    Id = g.GameID,
                    Image = g.Image,
                    Title = g.Title,
                    Rating = g.Rating,
                })
                .ToListAsync();

            Console.WriteLine($"Found {games.Count} games.");  // Debug output
            return games;
        }

        public async Task<List<GenreWithGames>> GetGamesByGenreAsync()
        {
            var games = await _context.Games
                .Where(g => !string.IsNullOrEmpty(g.Genres) && !string.IsNullOrEmpty(g.Image) && !string.IsNullOrEmpty(g.Movies))
                .ToListAsync();

            // Flatten the list: each entry will be one game per genre
            var genreGamePairs = games
                .SelectMany(g =>
                {
                    // Parse genre string into a list (e.g., ["Adventure", "RPG"])
                    var genresJson = g.Genres.Replace('\'', '\"');
                    var genres = System.Text.Json.JsonSerializer.Deserialize<List<string>>(genresJson);

                    return genres.Select(genre => new
                    {
                        Genre = genre,
                        Game = g,
                    });
                })
                .ToList();

            // Group by individual genre
            var genresWithGames = genreGamePairs
                .GroupBy(pair => pair.Genre)
                .Where(group => group.Count() >= 2)
                .OrderBy(g => g.Key)
                .Select(group => new GenreWithGames
                {
                    Genre = group.Key,
                    Image = group.FirstOrDefault().Game.Image,
                    Games = group.Select(g => new GameWithGenre
                    {
                        Id = g.Game.GameID,
                        Image = g.Game.Image,
                        Genre = g.Genre,
                        Movie = ExtractYouTubeVideoId(g.Game.Movies)
                    }).ToList()
                })
                .Take(10).ToList();

            return genresWithGames;
        }
        private string ExtractYouTubeVideoId(string url)
        {
            if (string.IsNullOrWhiteSpace(url)) return string.Empty;

            var match = Regex.Match(url, @"(?:youtube\.com\/(?:.*v=|.*\/v\/|.*embed\/)|youtu\.be\/)([^&\n?#]+)");
            return match.Success ? match.Groups[1].Value : string.Empty;
        }



        public async Task<List<string>> GetGameGenresAsync()
        {
            return await _context.Games.Select(g => g.Genres).ToListAsync();
        }

        public async Task<List<string>> GetGameSummeriesAsync()
        {
            return await _context.Games.Select(g => g.Summary).ToListAsync();
        }

        public async Task<List<string>> GetGameReviewsAsync()
        {
            return await _context.Games.Select(g => g.Reviews).ToListAsync();
        }

        public async Task<List<string>> GetGameImagesAsync()
        {
            return await _context.Games.Where(g => g.Image != null).Select(g => g.Image ?? string.Empty).ToListAsync();
        }

        public async Task<List<string>> GetGameMoviesAsync()
        {
            var movies = await _context.Games.Where(g => !string.IsNullOrEmpty(g.Movies)).Select(g => g.Movies).ToListAsync();

            // Split the comma-separated URLs into individual lists of URLs
            var splitMovies = movies
                .SelectMany(movies => movies.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries).Select(url => url.Trim()).Where(url => !string.IsNullOrEmpty(url))).ToList();

            return splitMovies;
        }
    }
}
