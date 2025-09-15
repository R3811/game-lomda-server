using System;
using System.Collections.Generic;

namespace Entitis.Entitis;

public partial class UserPackage
{
    public int UserId { get; set; }

    public int PackageId { get; set; }

    public DateOnly StartDate { get; set; }

    public DateOnly EndDate { get; set; }

    public virtual Package Package { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
