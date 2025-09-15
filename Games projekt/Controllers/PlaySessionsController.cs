using AutoMapper;
using Entitis.DTo.Players;
using Entitis.Entitis;
using Entitis.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Service;
using System.Security.Claims;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Games_projekt.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PlaySessionsController : ControllerBase
    {
        private readonly IMapper _mappingProfile;
        private readonly PlaySessionsService _playSessionsService;
        private readonly IGameItemRepository _gameItemRepository;
        public PlaySessionsController(IMapper mp, PlaySessionsService playSessionsService,IGameItemRepository gameItemRepository)
        {
            _mappingProfile = mp;
            _playSessionsService = playSessionsService;
            _gameItemRepository = gameItemRepository;
        }
        // GET: api/<PlaySessionsController>
        [Authorize(Roles = "Manager")]
        [HttpGet("PlaySessionByUserId")]
        public async Task<ActionResult<List<GetPlaySessionDTO>>> GetAllPlaySessionByUserId()
        {
            try
            {
                int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
                List<PlaySession> playSessions = await _playSessionsService.GetPlaySessionsByUserIdAsync(userId);

                var gameHierarchies = await _gameItemRepository.GetAllGamesAsync();
                
                var playSessionsToGet = _mappingProfile.Map<List<GetPlaySessionDTO>>(playSessions);

                foreach (var dto in playSessionsToGet)
                {
                    var game = gameHierarchies.FirstOrDefault(g => g.GameId == dto.GameId);
                    if (game != null)
                    {
                        dto.CurrentGameName = game.GameName;
                        dto.RootGameName = game.RootGameName;
                    }
                }

                return Ok(playSessionsToGet);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // GET api/<PlaySessionsController>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<PlaySessionsController>
        [Authorize(Roles = "Player")]
        [HttpPost]
        public async Task<IActionResult> PostPlaySession([FromBody] PostPlaySessionsDTO postPlaySessionsDTO)
        {
            try
            {
                int playerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));                
                PlaySession playSession = _mappingProfile.Map<PlaySession>(postPlaySessionsDTO);
                playSession.PlayerId = playerId;
                await _playSessionsService.AddPlaySession(playSession);

                return Ok();
            }
            catch (AggregateException aggEx)
            {
                var errorMessages = aggEx.InnerExceptions.Select(e => e.Message).ToList();
                return BadRequest(new { Errors = errorMessages });
            }
            catch (Exception ex)
            {
                var errorMessage = ex.InnerException?.Message ?? ex.Message;
                return BadRequest($"Error: {errorMessage}");
            }
        }

        // PUT api/<PlaySessionsController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<PlaySessionsController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
