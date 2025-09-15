using Data;
using Entitis.DTo.Games;
using Entitis.DTo.Players;
using Entitis.Entitis;
using Entitis.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace Service
{
    public class GameItemService
    {
        private readonly IGameItemRepository _gameItem;
        public GameItemService(IGameItemRepository gameItem)
        {
            _gameItem = gameItem;
        }
        public async Task<List<GetGameHierarchy>> GetAllGamesAsync()
        {
            return await _gameItem.GetAllGamesAsync();
        }

        public async Task PostGameAccessesAsync(PostPlayerGameAccessDTO gameAccessDTO)
        {
            try
            {
                bool allGamesExist = await _gameItem.IsValidateGameAccessAsync(gameAccessDTO.SelectedGames);
                if (!allGamesExist)
                    throw new ArgumentException("נמצאה אי התאמה במזהי המשחקים");

                foreach (var gameId in gameAccessDTO.SelectedGames)
                {
                    PlayerGameAccess gameAccess = new PlayerGameAccess
                    {
                        PlayerId = gameAccessDTO.PlayerId,
                        GameId = gameId,
                        IsInOrder = gameAccessDTO.IsInOrder
                        //רצוי להוסיף כאן רמה מינימלית ומקסימלית
                    };
                    await _gameItem.PostGameAccess(gameAccess);
                }
            }
            catch (Exception ex) {
                throw new ArgumentException("הוספת הרשאות לשחקן נכשלה");
            }

        }
        public async Task<List<AccessibleGameDto>> GetAccessibleGamesAsync(int playerId)
        {
           return await _gameItem.GetAccessibleGamesAsync(playerId);
        }

    }
}