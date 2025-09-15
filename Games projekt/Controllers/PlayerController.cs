using AutoMapper;
using Data;
using Entitis.DTo.Players;
using Entitis.Entitis;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Service;
using System.Security.Claims;
using System.Threading.Tasks;
using Player = Entitis.Entitis.Player;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Games_projekt.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PlayerController : ControllerBase
    {
        private readonly IMapper _mappingProfile;
        private readonly PlayerService _playerService;
        public PlayerController(PlayerService playerService, IMapper mp)
        {
            _playerService = playerService;
            _mappingProfile = mp;
        }
        // GET: api/<PlayerController>
        [Authorize]
        [HttpGet]
        public async Task<ActionResult<List<GetPlayerDTO>>> GetPlayersByUserId()
        {
            try
            {
                int userId = 0;
                string role = User.FindFirst(ClaimTypes.Role)?.Value;

                if (role == "Manager")
                {
                    userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
                }
                else if (role == "Player")
                {
                    userId = int.Parse(User.FindFirst("UserId")?.Value);
                }
                List<Player> playersOfUsers = await _playerService.GetPlayersByUserIdAsync(userId);
                List<GetPlayerDTO> playersOfUsersToGet = _mappingProfile.Map<List<GetPlayerDTO>>(playersOfUsers);
                return Ok(playersOfUsersToGet);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // GET api/<PlayerController>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<PlayerController>
        [Authorize(Roles = "Manager")]
        [HttpPost]
        public async Task<IActionResult> AddPlayer([FromBody] PostMainPlayerDTo mainPlayer)
        {
            try
            {  
                var pToSet = _mappingProfile.Map<Player>(mainPlayer);
                var gaToSet = _mappingProfile.Map<PostPlayerGameAccessDTO>(mainPlayer);
                int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
                int numOfPlayersAvailable = int.Parse(User.FindFirstValue("NumOfAvailablePlayers"));

                await _playerService.ValidateAndAddMainPlayerAsync(pToSet, gaToSet, userId,numOfPlayersAvailable);
                return Ok(new { pToSet, gaToSet, userId, numOfPlayersAvailable });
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


        // PUT api/<PlayerController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<PlayerController>/5
        [Authorize(Roles = "Manager")]
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                await _playerService.DeleteByIdAsync(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return NotFound("לא נמצא שחקן עם מזהה זה");
            }
        }
    }
}
       


