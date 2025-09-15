using AutoMapper;
using Entitis.DTo.PostMan_Game;
using Entitis.Entitis;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Service;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Games_projekt.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PostManController : ControllerBase
    {
        private readonly PostManService _postManService;
        private readonly IMapper _mappingProfile;
        public PostManController(PostManService postManService,IMapper mapper)
        {
            _postManService = postManService;
            _mappingProfile = mapper;
        }

        // GET: api/<MailboxesController>
        [HttpGet("Mail-Boxes")]
        public async Task<ActionResult<List<int>>> GetAllMailBoxes()
        {
            try
            {
                var mailboxes = await _postManService.GetAllMailboxesIdAsync();
                return Ok(mailboxes);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("Words")]
        public async Task<ActionResult<List<GetWordsDTO>>> GetWordsAsync()
        {
            try
            {
                List<Word> words = await _postManService.GetWordsAsync();
                List<GetWordsDTO> wordsToGet = _mappingProfile.Map<List<GetWordsDTO>>(words);
                return Ok(wordsToGet);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // GET api/<MailboxesController>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<MailboxesController>
        [HttpPost]
        public void Post([FromBody] string value)
        {
        }

        // PUT api/<MailboxesController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<MailboxesController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
