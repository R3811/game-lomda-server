using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entitis.Interfaces.ISupport
{
    public interface ISupporter
    {
       Task<IDbContextTransaction> BeginTransactionAsync();

        Task<string> IsValidPlayer(int playerId);

        Task<string> IsValidGame(int gameId);
    }
}
