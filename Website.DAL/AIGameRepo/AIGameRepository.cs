using Microsoft.EntityFrameworkCore;
using Website.DAL.DataModel;
using Website.DAL.Models;

namespace Website.DAL.AIGameRepo
{
    public class AIGameRepository : IAIGameRepository
    {
        private readonly MyDbContexts.MyDbContext _context;

        public AIGameRepository(MyDbContexts.MyDbContext context)
        {
            _context = context;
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

        public async Task AddSearchedGameAsync(int userId, int gameId)
        {
            bool alreadyExists = await _context.SearchedGames.AnyAsync(sg => sg.UserId == userId && sg.GameId == gameId);

            if (!alreadyExists)
            {
                var searchedGame = new SearchedGame
                {
                    UserId = userId,
                    GameId = gameId,
                    SearchDate = DateTime.UtcNow
                };

                await _context.SearchedGames.AddAsync(searchedGame);
                await _context.SaveChangesAsync();
            }
        }


        public async Task<List<GameWithTitle>> GetUserSearchedGamesAsync(int userId)
        {
            return await _context.SearchedGames
                .Where(sg => sg.UserId == userId)
                .OrderByDescending(sg => sg.SearchDate)
                .Select(sg => new GameWithTitle
                {
                    Id = sg.Game.GameID,
                    Title = sg.Game.Title,
                    Image = sg.Game.Image
                })
                .ToListAsync();
        }

    }
}

