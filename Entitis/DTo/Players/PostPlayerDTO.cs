using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entitis.DTo.Players
{
    public class PostPlayerDTO
    {
        public string PlayerName { get; set; } = null!;

        public int UserId { get; set; }

        public string PlayerPassword { get; set; } = null!;

        public DateOnly DateOfBirth { get; set; }

        public bool? IsActivePlayer { get; set; }

        public string? ProfilePicture { get; set; }

        public string? StartTime { get; set; }

        public string? EndTime { get; set; }

        public int? Duration { get; set; }
    }
}
