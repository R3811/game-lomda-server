using System;
using System.Collections.Generic;

namespace Entitis.Entitis;

public partial class PlaySession
{
    public int SessionsId { get; set; }

    public int PlayerId { get; set; }

    public int GameId { get; set; }

    public DateOnly? ActivityDate { get; set; }

    public int Score { get; set; }

    public TimeOnly Duration { get; set; }

    public TimeOnly StartTime { get; set; }

    public TimeOnly EndTime { get; set; }

    public virtual GameItem Game { get; set; } = null!;

    public virtual Player Player { get; set; } = null!;
}
