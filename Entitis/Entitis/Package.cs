using System;
using System.Collections.Generic;

namespace Entitis.Entitis;

public partial class Package
{
    public int PackageId { get; set; }

    public int? ParentId { get; set; }

    public string PackageName { get; set; } = null!;

    public string? PackageDescription { get; set; }

    public decimal? Price { get; set; }

    public int? NumberOfPlayers { get; set; }

    public int? ValidityPeriod { get; set; }

    public virtual ICollection<Package> InverseParent { get; set; } = new List<Package>();

    public virtual ICollection<PackageHistory> PackageHistories { get; set; } = new List<PackageHistory>();

    public virtual Package? Parent { get; set; }

    public virtual ICollection<UserPackage> UserPackages { get; set; } = new List<UserPackage>();
}
