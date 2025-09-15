using System;
using System.Collections.Generic;

namespace Entitis.Entitis;

public partial class ContactRequest
{
    public int RequestId { get; set; }

    public int? UserId { get; set; }

    public string FullName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Status { get; set; } = null!;

    public string DescriptionRequest { get; set; } = null!;

    public virtual User? User { get; set; }
}
