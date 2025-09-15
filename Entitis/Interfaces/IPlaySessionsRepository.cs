using Entitis.Entitis;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entitis.Interfaces
{
    public interface IPlaySessionsRepository
    {
       Task<bool> PlayerPlayedAsync(int playerId);
       Task AddPlaySession(PlaySession playSession);
        Task<List<PlaySession>> GetPlaySessionsByUserIdAsync(int userId);
    }
}
