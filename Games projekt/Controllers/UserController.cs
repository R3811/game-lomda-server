using AutoMapper;
using Entitis.DTo.Users;
using Entitis.Entitis;
using Microsoft.AspNetCore.Mvc;
using Service;
using System.Collections.Generic;
using System.Security.Claims;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Games_projekt.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IMapper _mappingProfile;
        private readonly UserPostService _userPostService;
        private readonly UserLoginService _userLoginService;

        public UserController(UserPostService userService,IMapper mp, UserLoginService userLoginService)
        {
            _userPostService = userService;
            _mappingProfile = mp;
            _userLoginService = userLoginService;
        }
        // GET: api/<UserController>
        [HttpGet]
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        // GET api/<UserController>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<UserController>
        [HttpPost]
        public async Task<IActionResult> PostUserAsync([FromBody] PostUserPackageTogtherDTO userPackageTogther)
        {
            try
            {
                var uToSet = _mappingProfile.Map<User>(userPackageTogther);
                var tempP = _mappingProfile.Map<PostUserPackageDTo>(userPackageTogther);
                var pToSet = _mappingProfile.Map<UserPackage>(tempP);
                await _userPostService.AddUserAndPackageAsync(uToSet, pToSet);
                return Ok();
            }
            catch (Exception ex)
            {
                var errorMessage = ex.InnerException?.Message ?? ex.Message;
                return BadRequest($"Error: {errorMessage}");
            }
        }
        [HttpPost("Correct-details")]
        public async Task<IActionResult> Correctdetails([FromBody] CorrectUserDetailsDTo correctUser)
        {
            try
            {
                await _userPostService.IsValidateUserDetails(correctUser);
                return Ok(new { success = true });
            }
            catch (AggregateException ex)
            {
                var errors = ex.InnerExceptions.Select(e => e.Message).ToList();
                return BadRequest(new { success = false, errors });
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] UserLoginDTo userLogin)
        {
            try
            {
                var (token, alertMessage) = await _userLoginService.ValidateLoginCreateToken(userLogin);
                if (token != null)
                {
                    return Ok(new { success = true, message = "התחברות הצליחה", Token = token, Alert = alertMessage });
                }
                else
                {
                    return Unauthorized(new { success = false, message = "פרטי ההתחברות שגויים" });
                }
            }
            catch (AggregateException)
            {
                return Unauthorized(new { success = false, message = "פרטי ההתחברות שגויים" });
            }
        }
        //[HttpPost("RememberMe")]
        //public async Task<IActionResult> RememberMe([FromBody] string[] tokens)
        //{

        //    foreach (string token in tokens) 
        //    {
        //        var userNamePassword = new UserNameAndPasswordDTO
        //        {
        //            Name = User.FindFirstValue(ClaimTypes.Name),
        //            Password = User.FindFirstValue(ClaimTypes.Name)
        //        };

        //        userNamePasswordList.Add(userNamePassword);
        //    }

        //}
        // PUT api/<UserController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<UserController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
