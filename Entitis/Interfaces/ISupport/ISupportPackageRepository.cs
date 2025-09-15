using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entitis.Interfaces.ISupport
{
    public interface ISupportPackageRepository
    {
        Task<int?> GetDaysValidFromPackageAsync(int packageId);
        Task <bool> IsPackageIdAsync(int packageId);
    }
}
