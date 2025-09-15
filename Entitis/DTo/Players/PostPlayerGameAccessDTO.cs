using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entitis.DTo.Players
{
    public class PostPlayerGameAccessDTO
    {
        public int PlayerId { get; set; }
        public int[] SelectedGames { get; set; }
        public bool IsInOrder { get; set; }
    }
}
