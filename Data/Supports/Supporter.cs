using Entitis.Entitis;
using Entitis.Interfaces;
using Entitis.Interfaces.ISupport;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Supports
{
    public class Supporter : ISupporter
    {
        private readonly DataContext _context;
        private readonly IPlayerRepository _playerRepository;
        private readonly IGameItemRepository _gameItemRepository;
        public Supporter(DataContext context,IGameItemRepository gameItemRepository, IPlayerRepository playerRepository)
        {
            _context = context;
            _playerRepository = playerRepository;
            _gameItemRepository = gameItemRepository;
        }
        public async Task<IDbContextTransaction> BeginTransactionAsync()
        {
            return await _context.Database.BeginTransactionAsync();
        }

        public async Task<string> IsValidPlayer(int playerId)
        {
            bool isPlayer = await _playerRepository.IsPlayerExist(playerId);
            if (isPlayer)
                return null;
            else
                return "שחקן לא קיים";
        }
        public async Task<string> IsValidGame(int gameId)
        {
            bool isGame = await _gameItemRepository.IsGameExist(gameId);
            if (isGame)
                return null;
            else
                return "משחק לא קיים";
        }
    }
}
