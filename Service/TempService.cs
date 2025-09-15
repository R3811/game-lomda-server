using Entitis.Entitis;
using Entitis.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class TempService
    {
        private readonly ITempRepository _empRepository;
        public TempService(ITempRepository empRepository)
        {
            _empRepository = empRepository;
        }
        public async Task AddRegisteredIfValidAsync(TemporaryRegistration registered)
        {
            if (registered.Email.Contains("@"))
            {
                await _empRepository.AddRegisteredAsync(registered);
            }
            else
            {
                throw new Exception("Email is invalid");
            }
        }

    }
}
