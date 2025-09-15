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
    public class SupportUserRepository: ISupportUserRepository
    {
        private readonly DataContext _context;
        public SupportUserRepository(DataContext data){
           
            _context = data;
        }
        public async Task<bool> IsUserIdAsync(int userId)
        {
             bool isUserId = await _context.Users.AnyAsync(u => u.UserId == userId);
            return isUserId;
        }
    }
}
