using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entitis.DTo.PostMan_Game
{
    public class GetWordsDTO
    {
        public int WordId { get; set; }

        public string WordText { get; set; } = null!;

        public string AudioWordUrl { get; set; }

        public int MailboxId { get; set; }

    }
}
