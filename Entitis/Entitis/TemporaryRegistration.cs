using System;
using System.Collections.Generic;

namespace Entitis.Entitis;

public partial class TemporaryRegistration
{
    public int RegisteredId { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public bool? ReceiveEmails { get; set; }

    public string Phone { get; set; } = null!;
}
