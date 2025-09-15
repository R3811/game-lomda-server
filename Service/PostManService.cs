using Data;
using Entitis.Entitis;
using Entitis.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class PostManService
    {
        private readonly IPostManRepository _postManRepository;
        public PostManService(IPostManRepository postManRepository)
        {
            _postManRepository = postManRepository;
        }

        public async Task<List<int>> GetAllMailboxesIdAsync()
        {
            return await _postManRepository.GetAllMailboxesIdAsync();
        }

        public async Task<List<Word>> GetWordsAsync()
        {
            return await _postManRepository.GetAllWordAsync();
        }
    }
}
