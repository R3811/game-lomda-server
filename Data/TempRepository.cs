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
    public class TempRepository : ITempRepository
    {
        private readonly DataContext _context;
        public TempRepository(DataContext dgb)
        {
            _context = dgb;
        }
        public async Task AddRegisteredAsync(TemporaryRegistration registered)
        {
            await _context.TemporaryRegistrations.AddAsync(registered);
            await _context.SaveChangesAsync();
        }
        public async Task<bool> IsTempExsist(string email)
        {
            Console.WriteLine("נכנס");
            bool exsistTemp = await _context.TemporaryRegistrations
            .AnyAsync(t => t.Email.ToLower().Trim() == email.ToLower().Trim());
            Console.WriteLine(exsistTemp);
            return exsistTemp;
        }
        public async Task RemoveRegistered(string email)
        {
            var result = await _context.TemporaryRegistrations.
                FirstOrDefaultAsync(t => t.Email == email);
            if (result != null)
            {
                _context.TemporaryRegistrations.Remove(result);
                await _context.SaveChangesAsync();
            }
            else
                throw new KeyNotFoundException("לא נמצא אובייקט עם מזהה זה.");
        }

    }
}
