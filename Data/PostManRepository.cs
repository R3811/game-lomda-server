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
    public class PostManRepository : IPostManRepository
    {
        private readonly DataContext _context;
        public PostManRepository(DataContext context)
        {
            _context = context;
        }
        public async Task<List<int>> GetAllMailboxesIdAsync()
        {
            return await _context.Mailboxes
                                   .Select(m => m.MailboxId)
                                   .ToListAsync();
        }
        public async Task<List<Word>> GetAllWordAsync()
        {
            return await _context.Words
            .Include(w => w.MailboxWords)
            .ToListAsync();
        }
    }
}
