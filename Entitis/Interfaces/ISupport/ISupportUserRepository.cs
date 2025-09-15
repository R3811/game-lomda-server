using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entitis.Interfaces.ISupport
{
    public interface ISupportUserRepository
    {
        Task<bool> IsUserIdAsync(int userId);
    }
}
