using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entitis.DTo.Players
{
    public class GetPlaySessionDTO
    {
        public int GameId { get; set; }

        public int PlayerId { get; set; }

        public string PlayerName { get; set; }
        public DateOnly? ActivityDate { get; set; }

        public int Score { get; set; }

        public string Duration { get; set; }

        public string StartTime { get; set; }

        public string EndTime { get; set; }

        public string CurrentGameName { get; set; }
        public string RootGameName { get; set; }
    }
}
