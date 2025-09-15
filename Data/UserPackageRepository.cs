using Entitis.Entitis;
using Entitis.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data
{
    public class UserPackageRepository: IUserPackageRepository
    {
        private readonly DataContext _context;
        public UserPackageRepository(DataContext context)
        {
            _context = context;
        }
        public async Task<bool> IsCombinationExists(int userId, DateOnly startDate, int packageId)
        {
            return await _context.UserPackages
           .AnyAsync(sp => sp.UserId == userId && sp.StartDate == startDate && sp.PackageId == packageId);
        }                
        public async Task AddUserPackageAsync(UserPackage userPackage)
        {
            await _context.UserPackages.AddAsync(userPackage);
            await _context.SaveChangesAsync();
        }
    }
}
