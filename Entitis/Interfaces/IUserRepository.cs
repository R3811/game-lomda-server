using Entitis.Entitis;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entitis.Interfaces
{
    public interface IUserRepository
    {
        Task AddUserAsync(User user);
        Task<User> GetUserByManagerPasswordAsync(string managerPassword);
        Task<bool> IsSubscriptionPrefixExsistAsync(string subscriptionPrefix);
        Task<User> GetUserBySubscriptionPrefixAsync(string subscriptionPrefix);
        Task<bool> IsManagerPasswordExsistAsync(string managerPassword);
        Task<bool> IsEmailExsistAsync(string email);
        Task<int> GetAvailablePlayersAsync(int userId);
        Task<UserPackage?> GetUserActivePackageAsync(int userId);

    }
}
