using Entitis.Entitis;
using Microsoft.AspNetCore.Mvc;
using Service;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Games_projekt.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PackagesController : ControllerBase
    {
        private readonly PackagesService _packagesService;
        public PackagesController(PackagesService packagesService)
        {
            _packagesService = packagesService;
        }
        // GET: api/<PackagesController>
        [HttpGet]
        public async Task<ActionResult<List<Package>>> GetAsync()
        {
            try
            {
                List<Package> packages = await _packagesService.GetAllPackagesAsync();
                return Ok(packages);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // GET api/<PackagesController>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<PackagesController>
        [HttpPost]
        public void Post([FromBody] string value)
        {
        }

        // PUT api/<PackagesController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<PackagesController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
