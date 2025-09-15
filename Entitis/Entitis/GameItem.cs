using System;
using System.Collections.Generic;

namespace Entitis.Entitis;

public partial class GameItem
{
    public int GameId { get; set; }

    public string GameType { get; set; } = null!;

    public string GameName { get; set; } = null!;

    public int? ParentGameId { get; set; }

    public string Instructions { get; set; } = null!;

    public string? IconUrl { get; set; }

    public virtual ICollection<GameItem> InverseParentGame { get; set; } = new List<GameItem>();

    public virtual GameItem? ParentGame { get; set; }

    public virtual ICollection<PlaySession> PlaySessions { get; set; } = new List<PlaySession>();

    public virtual ICollection<PlayerGameAccess> PlayerGameAccesses { get; set; } = new List<PlayerGameAccess>();

    public virtual ICollection<Player> Players { get; set; } = new List<Player>();
}
