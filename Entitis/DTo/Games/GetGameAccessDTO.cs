using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entitis.DTo.Games
{
    public class GetGameAccessDTO
    {
        public int GameId { get; set; }

        public string GameType { get; set; } = null!;

        public string GameName { get; set; } = null!;

        public int? ParentGameId { get; set; }

        public string Instructions { get; set; } = null!;


        public int Level { get; set; }

        public string? IconUrl { get; set; }

    }
}
