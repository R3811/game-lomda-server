using Data;
using Entitis.Entitis;
using Entitis.Helpers;
using Entitis.Interfaces;
using Entitis.Interfaces.ISupport;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class PlaySessionsService
    {
        private readonly IPlaySessionsRepository _sessionRepository;
        private readonly ValidateClass _validateClass;
        private readonly ISupporter _supporter;

        public PlaySessionsService(IPlaySessionsRepository sessionRepository, ValidateClass validateClass,ISupporter supporter)
        {
            _sessionRepository = sessionRepository;
            _validateClass = validateClass;
            _supporter = supporter;
        }
        public async Task AddPlaySession(PlaySession playSession)
        {
            List<string> errors = await ValidPlaySession(playSession);
            if (errors.Any())
            {
                throw new AggregateException("שגיאות בוולידציה", errors.Select(e => new Exception(e)));
            }

            await _sessionRepository.AddPlaySession(playSession);
        }

        public async Task<List<string>> ValidPlaySession(PlaySession playSession)
        {
            var errors = new List<string>();

            string scoreErr = _validateClass.IsValidScore(playSession.Score);
            if (scoreErr != null) 
                errors.Add(scoreErr);

            string playerIdErr = await _supporter.IsValidPlayer(playSession.PlayerId);
            if (playerIdErr != null)
                errors.Add(playerIdErr);

            string gameIdErr = await _supporter.IsValidGame(playSession.GameId);
            if (gameIdErr != null)
                errors.Add(playerIdErr);

            string timesErr = _validateClass.ValidateTimes(playSession.StartTime, playSession.EndTime,playSession.Duration);
            if (timesErr != null)
                errors.Add(timesErr);

            return errors;
        }

        public async Task<List<PlaySession>> GetPlaySessionsByUserIdAsync(int userId)
        {
            return await _sessionRepository.GetPlaySessionsByUserIdAsync(userId);
        }   
    }
}
