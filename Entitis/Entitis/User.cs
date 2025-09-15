using System;
using System.Collections.Generic;

namespace Entitis.Entitis;

public partial class User
{
    public int UserId { get; set; }

    public string ManagerPassword { get; set; } = null!;

    public string SubscriptionPrefix { get; set; } = null!;

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public bool? ReceiveEmails { get; set; }

    public string Phone { get; set; } = null!;

    public virtual ICollection<ContactRequest> ContactRequests { get; set; } = new List<ContactRequest>();

    public virtual ICollection<PackageHistory> PackageHistories { get; set; } = new List<PackageHistory>();

    public virtual ICollection<Player> Players { get; set; } = new List<Player>();

    public virtual ICollection<UserPackage> UserPackages { get; set; } = new List<UserPackage>();
}
