using Entitis.DTo.Games;
using Entitis.Entitis;
using Entitis.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data
{
    public class GameItemRepository : IGameItemRepository
    {
        private readonly DataContext _context;
        public GameItemRepository(DataContext context)
        { 
            _context = context; 
        }
        public async Task<List<GetGameHierarchy>> GetAllGamesAsync()
        {
            return await _context.GetGamesAsync();
        }
        public async Task<bool> IsValidateGameAccessAsync(int[] gamesAccess)
        {
            var validGameIds = await _context.GameItems
            .Where(g => gamesAccess.Contains(g.GameId))
            .Select(g => g.GameId)
            .ToListAsync();

            bool allGamesExist = gamesAccess.All(id => validGameIds.Contains(id));

            return allGamesExist;
        }
        public async Task PostGameAccess(PlayerGameAccess gameAccess)
        {
            await _context.AddAsync(gameAccess);
            await _context.SaveChangesAsync();
        }
        public async Task<List<AccessibleGameDto>> GetAccessibleGamesAsync(int playerId)
        {
            return await _context.AccessibleGames
                .FromSqlRaw("EXEC dbo.GetAccessibleGames @PlayerID = {0}", playerId)
                .ToListAsync();
        }
        public async Task<bool> IsGameExist(int gameId)
        {
            bool isGame = await _context.GameItems.AnyAsync(g => g.GameId == gameId);
            return isGame;
        }
    }
}
