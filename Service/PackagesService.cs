using Entitis.Entitis;
using Entitis.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class PackagesService
    {
        private readonly IPackagesRepository _packagesRepository;
        public PackagesService(IPackagesRepository packagesRepository)
        {
            _packagesRepository = packagesRepository;
        }

        public async Task<List<Package>> GetAllPackagesAsync() { 
            
            return await _packagesRepository.GetAllPackagesAsync();
        }

    }
}
