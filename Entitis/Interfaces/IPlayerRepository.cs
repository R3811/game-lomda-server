using Entitis.Entitis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entitis.Interfaces
{
    public interface IPlayerRepository
    {
        Task<List<Player>> GetPlayersByUserIdAsync(int userId);
        Task<int> AddPlayerAsync(Player player);
        Task<bool> IsPlayerPasswordInUserAsync(string playerPassword, int userId);
        Task<Player?> GetPlayerByPasswordInUserAsync(string playerPassword, int userId);
        Task DeleteByIdAsync(int id);
        Task<bool> IsPlayerExist(int playerId);
    }
}