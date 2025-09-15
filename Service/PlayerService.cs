using Data;
using Data.Supports;
using Entitis.DTo.Players;
using Entitis.Entitis;
using Entitis.Helpers;
using Entitis.Interfaces;
using Entitis.Interfaces.ISupport;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Service
{
   
    public class PlayerService
    {
        private readonly IPlayerRepository _playerRepository;
        private readonly ISupportUserRepository _supportUserRepository;
        private readonly ValidateClass _validateClass;
        private readonly ISupporter _supporter;
        private readonly GameItemService _gameItemService;
        private readonly IPlaySessionsRepository _playSessionsRepository;
        public PlayerService(IPlayerRepository playerRepository, ISupportUserRepository sur, 
            ValidateClass validateClass, ISupporter supporter, GameItemService gameItemService, IPlaySessionsRepository laySessionsRepository)
        {
            _playerRepository = playerRepository;
            _supportUserRepository = sur;
            _validateClass = validateClass;
            _supporter = supporter;
            _gameItemService = gameItemService;
            _playSessionsRepository = laySessionsRepository;
        }
        public async Task<List<Entitis.Entitis.Player>> GetPlayersByUserIdAsync(int userId)
        {
            return await _playerRepository.GetPlayersByUserIdAsync(userId);
        }
        public async Task<string> ValidateUserIdAsync(int id)
        {
            bool existingUsers = await _supportUserRepository.IsUserIdAsync(id);
            if (!existingUsers)
                return "שגיאה: חשבון מנוי זה לא קיים במערכת";

            return null;
        }
        
        public async Task<string> ValidatePasswordAsync(string password, int userId)
        {
            bool existingPasswords = await _playerRepository.IsPlayerPasswordInUserAsync(password,userId);
         
            if (existingPasswords)
                return "שגיאה: סיסמא זו כבר בשימוש בחשבון זה";

            return null;
        }
    
        public async Task<List<string>> ValidatePlayer(Entitis.Entitis.Player player)
        {
            var errors = new List<string>();

            string userIdError = await ValidateUserIdAsync(player.UserId);
            if (userIdError != null)
            {
                errors.Add(userIdError);
            }

            var nameError = _validateClass.ValidateName(player.PlayerName);
            if (nameError != null)
            {
                errors.Add(nameError);
            }

            string passwordError = await ValidatePasswordAsync(player.PlayerPassword,player.UserId);
            if (passwordError != null)
            {
                errors.Add(passwordError);
            }

            var dobError = _validateClass.ValidateDateOfBirth(player.DateOfBirth);
            if (dobError != null)
            {
                errors.Add(dobError);
            }

            return errors;

        }
        public async Task ValidateAndAddMainPlayerAsync(Entitis.Entitis.Player player, PostPlayerGameAccessDTO gameAccessDTO,int userId,int numOfPlayersAvailable)
        {
            using (var transaction = await _supporter.BeginTransactionAsync())
            {
                try
                {
                    int playerId = await AddPlayerAsync(player,userId,numOfPlayersAvailable);
                    gameAccessDTO.PlayerId = playerId;

                    await _gameItemService.PostGameAccessesAsync(gameAccessDTO);

                    await transaction.CommitAsync();

                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            }
        }

        public async Task<int> AddPlayerAsync(Entitis.Entitis.Player player,int userId, int numOfPlayersAvailable)
        {
            try
            {
                player.UserId = userId;
                if (player.UserId == null)
                    throw new ArgumentException("לא נמצא חשבון מנוי תואם");
                if (numOfPlayersAvailable <= 0)
                    throw new ArgumentException("הגעת לסך השחקנים המקסימלי לחבילה זו");

                List<string> errors = await ValidatePlayer(player);
                if (errors.Any())
                {
                    throw new AggregateException("שגיאות בוולידציה", errors.Select(e => new Exception(e)));
                }

                await _playerRepository.AddPlayerAsync(player);
                return player.PlayerId;
            }
            catch (Exception ex)
            {
                throw new Exception($"שגיאה בהוספת שחקן: {ex.Message}");
            }
        }
        public async Task DeleteByIdAsync(int id)
        {
            bool isPlayed = await _playSessionsRepository.PlayerPlayedAsync(id);
            if (isPlayed)
                throw new Exception("לא ניתן למחוק שחקן זה");
            
            await _playerRepository.DeleteByIdAsync(id);
        }
    }
}
