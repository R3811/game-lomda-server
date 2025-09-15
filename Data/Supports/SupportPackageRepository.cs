using Entitis.Entitis;
using Entitis.Interfaces.ISupport;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Supports
{
    public class SupportPackageRepository:ISupportPackageRepository
    {
        private readonly DataContext _context;
        public SupportPackageRepository(DataContext context)
        {
            _context = context;
        }
        public async Task<int?> GetDaysValidFromPackageAsync(int packageId)
        {
            var validityPeriod = await _context.Packages
                .Where(p => p.PackageId == packageId)
                .Select(p => p.ValidityPeriod)
                .FirstOrDefaultAsync();

            return validityPeriod;
        }
        public async Task<bool> IsPackageIdAsync(int packageId)
        {
            bool isPackageId =await _context.Packages.AnyAsync(p => p.PackageId == packageId);
            return isPackageId;
        }
    }
}
