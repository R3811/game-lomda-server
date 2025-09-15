using Entitis.DTo.Games;
using Entitis.Entitis;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entitis.Interfaces
{
    public interface IGameItemRepository
    {
        Task<List<GetGameHierarchy>> GetAllGamesAsync();
        Task<bool> IsValidateGameAccessAsync(int[] gamesAccess);
        Task PostGameAccess(PlayerGameAccess gameAccess);
        Task<List<AccessibleGameDto>> GetAccessibleGamesAsync(int playerId);

        Task<bool> IsGameExist(int gameId);
    }
}
