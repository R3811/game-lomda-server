using System;
using System.Collections.Generic;

namespace Entitis.Entitis;

public partial class PlayerGameAccess
{
    public int AccessId { get; set; }

    public int PlayerId { get; set; }

    public int GameId { get; set; }

    public int? MinLevel { get; set; }

    public int? MaxLevel { get; set; }

    public bool? IsInOrder { get; set; }

    public virtual GameItem Game { get; set; } = null!;

    public virtual Player Player { get; set; } = null!;
}
