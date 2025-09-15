using System;
using System.Collections.Generic;

namespace Entitis.Entitis;

public partial class PackageHistory
{
    public int PackageId { get; set; }

    public int UserId { get; set; }

    public DateOnly ExpirationDate { get; set; }

    public virtual Package Package { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
