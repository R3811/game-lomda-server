using Entitis.Entitis;
using Entitis.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data
{
    public class UserRepository : IUserRepository
    {
        private readonly DataContext _context;
        public UserRepository(DataContext db)
        {
            _context = db;
        }
        public async Task AddUserAsync(User user)
        {
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
        }

        public async Task<User> GetUserByManagerPasswordAsync(string managerPassword)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.ManagerPassword == managerPassword);
        }

        public async Task<User> GetUserBySubscriptionPrefixAsync(string subscriptionPrefix)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.SubscriptionPrefix == subscriptionPrefix);

        }

        public async Task<bool> IsEmailExsistAsync(string email)
        {
            return await _context.Users.AnyAsync(u => u.Email == email);
        }

        public async Task<bool> IsManagerPasswordExsistAsync(string managerPassword)
        {
            bool isManager = await _context.Users.AnyAsync(u => u.ManagerPassword == managerPassword);
            return isManager;
        }

        public async Task<bool> IsSubscriptionPrefixExsistAsync(string subscriptionPrefix)
        {
            return await _context.Users.AnyAsync(u => u.SubscriptionPrefix == subscriptionPrefix);
        }
        public async Task<int> GetAvailablePlayersAsync(int userId)
        {
            var userIdParam = new SqlParameter("@UserId", userId);

            var availablePlayersParam = new SqlParameter
            {
                ParameterName = "@AvailablePlayers",
                SqlDbType = System.Data.SqlDbType.Int,
                Direction = System.Data.ParameterDirection.Output
            };

            try
            {
                await _context.Database.ExecuteSqlRawAsync(
                    "EXEC [dbo].[GetAvailablePlayers] @UserId, @AvailablePlayers OUTPUT",
                    userIdParam,
                    availablePlayersParam
                );

                return (int)availablePlayersParam.Value;
            }
            catch (SqlException ex) when (ex.Message.Contains("No package found"))
            {
                throw new InvalidOperationException("למשתמש אין חבילה", ex);
            }
        }

        public async Task<UserPackage?> GetUserActivePackageAsync(int userId)
        {
            return await _context.UserPackages
                .Include(up => up.Package)
                .FirstOrDefaultAsync(up => up.UserId == userId);
        }

    }
}

