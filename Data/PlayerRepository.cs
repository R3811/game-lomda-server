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
    public class Player : IPlayerRepository
    {
        private readonly DataContext _context;
        public Player(DataContext context)
        {
            _context = context;
        }
        public async Task<List<Entitis.Entitis.Player>> GetPlayersByUserIdAsync(int userId)
        {
            List<Entitis.Entitis.Player> playersOfUsers = await _context.Players
                .Where(p => p.UserId == userId)
                .ToListAsync();
            return playersOfUsers;
        }
        public async Task<int> AddPlayerAsync(Entitis.Entitis.Player player)
        {
            await _context.Players.AddAsync(player);
            await _context.SaveChangesAsync();
            return player.PlayerId;
        }
        public async Task<bool> IsPlayerPasswordInUserAsync(string playerPassword, int userId)
        {
            bool isPlayerPassword = await _context.Players
                .AnyAsync(p => p.PlayerPassword == playerPassword && p.UserId == userId);
            return isPlayerPassword;
        }
        public async Task<Entitis.Entitis.Player?> GetPlayerByPasswordInUserAsync(string playerPassword, int userId)
        {
            Entitis.Entitis.Player? playerByPassword = await _context.Players
                .FirstOrDefaultAsync(p => p.PlayerPassword == playerPassword && p.UserId == userId);
            return playerByPassword;
        }
        public async Task<int?> GetAvailablePlayersFromPackage(int userId)
        {
            var availablePlayers = await _context.Database.ExecuteSqlRawAsync("SELECT dbo.GetAvailablePlayers({0})", userId);
            return availablePlayers;
        }
        public async Task DeleteByIdAsync(int id)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var player = await _context.Players
                    .Include(p => p.PlaySessions)
                    .Include(p => p.PlayerGameAccesses)
                    .FirstOrDefaultAsync(p => p.PlayerId == id);

                if (player == null)
                {
                    throw new Exception("Player not found.");
                }

                if (player.PlaySessions.Any())
                {
                    _context.PlaySessions.RemoveRange(player.PlaySessions);
                }

                if (player.PlayerGameAccesses.Any())
                {
                    _context.PlayerGameAccesses.RemoveRange(player.PlayerGameAccesses);
                }

                _context.Players.Remove(player);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;  
            }
        }
        public async Task<bool> IsPlayerExist(int playerId)
        {
            bool isPlayer = await _context.Players.AnyAsync(p => p.PlayerId == playerId);
            return isPlayer;
        }
    }
}
