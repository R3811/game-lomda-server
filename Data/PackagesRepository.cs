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
    public class PackagesRepository : IPackagesRepository
    {
        private readonly DataContext _context;
        public PackagesRepository(DataContext context)
        {
            _context = context;
        }
        public async Task< List<Package>> GetAllPackagesAsync()
        {
            return await _context.Packages.ToListAsync();
        }
    }
}
