using System;
using System.Collections.Generic;

namespace Entitis.Entitis;

public partial class Player
{
    public int PlayerId { get; set; }

    public int UserId { get; set; }

    public string PlayerName { get; set; } = null!;

    public string PlayerPassword { get; set; } = null!;

    public DateOnly DateOfBirth { get; set; }

    public bool? IsActivePlayer { get; set; }

    public int? LastGameId { get; set; }

    public string? ProfilePicture { get; set; }

    public TimeOnly? StartTime { get; set; }

    public TimeOnly? EndTime { get; set; }

    public int? Duration { get; set; }

    public virtual GameItem? LastGame { get; set; }

    public virtual ICollection<PlaySession> PlaySessions { get; set; } = new List<PlaySession>();

    public virtual ICollection<PlayerGameAccess> PlayerGameAccesses { get; set; } = new List<PlayerGameAccess>();

    public virtual User User { get; set; } = null!;
}
