using AutoMapper;
using Entitis.DTo.Games;
using Entitis.Entitis;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Service;
using System.Security.Claims;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Games_projekt.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class GameItemController : ControllerBase
    {
        private readonly GameItemService _gameItemService;
        private readonly IMapper _mappingProfile;

        public GameItemController(GameItemService gameItemService, IMapper mp)
        {
            _gameItemService = gameItemService;
            _mappingProfile = mp;
        }
        // GET: api/<GameItemController>
        [HttpGet("GameHierarchy")]
        public async Task<ActionResult<List<GetGameAccessDTO>>> GetGameHierarchyAsync()
        {
            try
            {
                List<GetGameHierarchy> allGames = await _gameItemService.GetAllGamesAsync();
                List<GetGameAccessDTO> allGamesToGet =_mappingProfile.Map<List<GetGameAccessDTO>>(allGames);
                return Ok(allGamesToGet);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "שגיאה בשרת: " + ex.Message);
            }
        }

        [HttpGet("AccessibleGame")]
        public async Task<ActionResult<List<AccessibleGameDto>>> GetAccessibleGamesAsync()
        {
            try
            {
                string role = User.FindFirst(ClaimTypes.Role)?.Value;

                if (role == "Manager")
                {
                    List<GetGameHierarchy> allGames = await _gameItemService.GetAllGamesAsync();
                    List<AccessibleGameDto> allGamesToGet = _mappingProfile.Map<List<AccessibleGameDto>>(allGames);
                    return Ok(allGamesToGet);
                }
                else 
                {
                    int playerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
                    List<AccessibleGameDto> accessibleGame = await _gameItemService.GetAccessibleGamesAsync(playerId);
                    return Ok(accessibleGame);
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, "שגיאה בשרת: " + ex.Message);
            }
        }

        // GET api/<GameItemController>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<GameItemController>
        [HttpPost]
        public void Post([FromBody] string value)
        {
        }

        // PUT api/<GameItemController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<GameItemController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
