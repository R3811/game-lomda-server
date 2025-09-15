using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Entitis.DTo.Players
{
    public class PostMainPlayerDTo
    {
        public string PlayerName { get; set; } = null!;

        public string PlayerPassword { get; set; } = null!;

        public DateOnly DateOfBirth { get; set; }

        public bool? IsActivePlayer { get; set; }

        public string? ProfilePicture { get; set; }

        public int[] SelectedGames { get; set; }

        public bool IsInOrder {  get; set; }

        public string? StartTime { get; set; }

        public string? EndTime { get; set; }

        public int? Duration { get; set; }

    }
};




