using Entitis.Entitis;
using Entitis.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Data
{
    public class PlaySessionsRepository : IPlaySessionsRepository
    {
        private readonly DataContext _context;
        public PlaySessionsRepository(DataContext context)
        {
            _context = context;
        }
        public async Task<bool> PlayerPlayedAsync(int playerId)
        {
            return await _context.PlaySessions.AnyAsync(p => p.PlayerId == playerId);
        }

        public async Task AddPlaySession(PlaySession playSession)
        {
            await _context.PlaySessions.AddAsync(playSession);
            await _context.SaveChangesAsync();
        }
        public async Task<List<PlaySession>> GetPlaySessionsByUserIdAsync(int userId)
        {
            var sessions = await _context.PlaySessions
              .Include(ps => ps.Player)
              .Where(ps => ps.Player.UserId == userId)
              .ToListAsync();

            return sessions;
        }
    }
}
