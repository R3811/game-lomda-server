using Entitis.DTo.Users;
using Entitis.Entitis;
using Entitis.Interfaces;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class UserLoginService
    {
        private readonly IUserRepository _userRepository;
        private readonly IConfiguration _configuration;
        private readonly IPlayerRepository _playerRepository;
        public UserLoginService(IUserRepository userRepository, IConfiguration configuration, IPlayerRepository playerRepository)
        {
            _userRepository = userRepository;
            _configuration = configuration;
            _playerRepository = playerRepository;
        }

        public async Task<(string Token, string? Alert)> ValidateLoginCreateToken(UserLoginDTo userLogin)
        {
            if (userLogin.Type == "Manager")
            {
                User user = await ValidateUserCredentials(userLogin);
                if (user != null)
                {
                    string userToken = await CreateToken(user);
                    string? alertMessage = await CheckPackageValidityAsync(user);
                    return (userToken, alertMessage);
                }
                throw new Exception("פרטי התחברות שגויים");
            }
            else
            {
                Player player = await ValidatePlayerCredentials(userLogin);
                if (player != null)
                {
                    string playerToken = await CreateToken(player);
                    return (playerToken, null); // ל־Player אין חבילות
                }
                throw new Exception("פרטי התחברות שגויים");
            }
        }
        public async Task<User> ValidateUserCredentials(UserLoginDTo userLogin)
        {
            User user = await _userRepository.GetUserByManagerPasswordAsync(userLogin.Password);
            if (user == null)
            {
                throw new ArgumentException("שגיאה בפרטי מנוי");
            }

            if (!IsValidUserName(user, userLogin.Name))
            {
                throw new ArgumentException("שגיאה בפרטי מנוי");
            }

            return user;
        }

        public async Task<Player> ValidatePlayerCredentials(UserLoginDTo userLogin)
        {
            if(userLogin.Password.Length == 10) { 
                 string userSubscriptionPrefix = userLogin.Password.Substring(0, 5);
                 string playerPassword = userLogin.Password.Substring(userLogin.Password.Length - 5);

                User UserAcount = await _userRepository.GetUserBySubscriptionPrefixAsync(userSubscriptionPrefix);
                if (UserAcount !=null)
                {
                    Entitis.Entitis.Player? player = await _playerRepository.GetPlayerByPasswordInUserAsync(playerPassword, UserAcount.UserId);
                    if (player == null)                
                        throw new Exception("שגיאה בפרטי שחקן");
                    
                    if (player.PlayerName != userLogin.Name)
                        throw new Exception("שגיאה בפרטי שחקן");
                
                    return player;
                }
    
                throw new Exception("שגיאה בפרטי שחקן");
            }
            throw new Exception("סיסמא לא חוקית");
        }
        public async Task<string> CreateToken(User user)
        {
            int availablePlayers = await _userRepository.GetAvailablePlayersAsync(user.UserId);
            List<Claim> claims = new List<Claim>()
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim(ClaimTypes.Name, user.FirstName + ' ' + user.LastName),
                new Claim(ClaimTypes.Role, "Manager"),
                new Claim ("NumOfAvailablePlayers", availablePlayers.ToString())
            };
            var secretKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration.GetValue<string>("JWT:Key")));
            var signinCredentials = new SigningCredentials(secretKey, SecurityAlgorithms.HmacSha256);
            var tokeOptions = new JwtSecurityToken(
                   issuer: _configuration.GetValue<string>("JWT:Issuer"),
                   audience: _configuration.GetValue<string>("JWT:Audience"),
                   expires: DateTime.UtcNow.AddYears(5),
                   claims: claims,
                   signingCredentials: signinCredentials
            );
            string userToken = new JwtSecurityTokenHandler().WriteToken(tokeOptions);
            return userToken;
        }

        public async Task<string> CreateToken(Player player)
        {
            List<Claim> claims = new List<Claim>()
            {
                new Claim(ClaimTypes.NameIdentifier, player.PlayerId.ToString()),
                new Claim(ClaimTypes.Name, player.PlayerName),
                new Claim(ClaimTypes.Role, "Player"),
                new Claim("IsActive", player.IsActivePlayer.ToString()),
                new Claim("UserId",player.UserId.ToString())
            };
            var secretKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration.GetValue<string>("JWT:Key")));
            var signinCredentials = new SigningCredentials(secretKey, SecurityAlgorithms.HmacSha256);
            var tokeOptions = new JwtSecurityToken(
                   issuer: _configuration.GetValue<string>("JWT:Issuer"),
                   audience: _configuration.GetValue<string>("JWT:Audience"),
                   expires: DateTime.UtcNow.AddYears(5),
                   claims: claims,
                   signingCredentials: signinCredentials
            );
            string playerToken = new JwtSecurityTokenHandler().WriteToken(tokeOptions);
            return playerToken;

        }
        private bool IsValidUserName(User user, string name)
        {
            string fullName1 = $"{user.FirstName} {user.LastName}";
            string fullName2 = $"{user.LastName} {user.FirstName}";
            return string.Equals(fullName1, name, StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(fullName2, name, StringComparison.OrdinalIgnoreCase);
        }

        private async Task<string?> CheckPackageValidityAsync(User user)
        {
            var userPackage = await _userRepository.GetUserActivePackageAsync(user.UserId);
            if (userPackage == null) return null;

            DateTime endDate = userPackage.EndDate.ToDateTime(TimeOnly.MinValue);
            int durationDays = userPackage.Package.ValidityPeriod ?? 0;

            if (durationDays >= 365) 
            {
                if (DateTime.Today >= endDate.AddMonths(-1))
                    return "חבילתך עומדת להסתיים בעוד פחות מחודש";
            }
            else if (durationDays >= 30)
            {
                if (DateTime.Today >= endDate.AddDays(-7))
                    return "חבילתך עומדת להסתיים בעוד פחות משבוע";
            }
            return null;
        }
    }
}