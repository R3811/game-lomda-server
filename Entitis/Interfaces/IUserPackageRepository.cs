using Entitis.Entitis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entitis.Interfaces
{
    public interface IUserPackageRepository
    {
        Task AddUserPackageAsync(UserPackage userPackage);
        Task<bool> IsCombinationExists(int userId, DateOnly startDate, int packageId);
        
    }
}
