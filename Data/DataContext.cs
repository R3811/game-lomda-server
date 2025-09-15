using Entitis.DTo.Games;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Entitis.Entitis;

public partial class DataContext : DbContext
{
    public DataContext()
    {
    }

    public DataContext(DbContextOptions<DataContext> options)
        : base(options)
    {
    }

    public virtual DbSet<ContactRequest> ContactRequests { get; set; }

    public virtual DbSet<GameItem> GameItems { get; set; }

    public async Task<List<GetGameHierarchy>> GetGamesAsync()
    {
        return await this.Set<GetGameHierarchy>()
                         .FromSqlRaw("SELECT * FROM GetGameHierarchy()")
                         .ToListAsync();
    }

    public virtual DbSet<Mailbox> Mailboxes { get; set; }

    public virtual DbSet<MailboxWord> MailboxWords { get; set; }

    public virtual DbSet<Package> Packages { get; set; }

    public virtual DbSet<PackageHistory> PackageHistories { get; set; }

    public virtual DbSet<PlaySession> PlaySessions { get; set; }

    public virtual DbSet<Player> Players { get; set; }

    public virtual DbSet<PlayerGameAccess> PlayerGameAccesses { get; set; }

    public DbSet<AccessibleGameDto> AccessibleGames { get; set; }

    public virtual DbSet<TemporaryRegistration> TemporaryRegistrations { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserPackage> UserPackages { get; set; }

    public virtual DbSet<Word> Words { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code.
        => optionsBuilder.UseSqlServer("Server=DESKTOP-6ODKT7K;Database=DidacdicGamesDB;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ContactRequest>(entity =>
        {
            entity.HasKey(e => e.RequestId);

            entity.Property(e => e.RequestId).HasColumnName("RequestID");
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.FullName).HasMaxLength(50);
            entity.Property(e => e.Status)
                .HasMaxLength(100)
                .HasDefaultValue("חדש");
            entity.Property(e => e.UserId).HasColumnName("UserID");

            entity.HasOne(d => d.User).WithMany(p => p.ContactRequests)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_ContactRequests_UserID");
        });

        modelBuilder.Entity<GameItem>(entity =>
        {
            entity.HasKey(e => e.GameId);

            entity.Property(e => e.GameId).HasColumnName("GameID");
            entity.Property(e => e.GameName).HasMaxLength(50);
            entity.Property(e => e.GameType).HasMaxLength(30);
            entity.Property(e => e.IconUrl).HasMaxLength(255);
            entity.Property(e => e.Instructions).HasMaxLength(500);
            entity.Property(e => e.ParentGameId).HasColumnName("ParentGameID");

            entity.HasOne(d => d.ParentGame).WithMany(p => p.InverseParentGame)
                .HasForeignKey(d => d.ParentGameId)
                .HasConstraintName("FK_GameItems_ParentGameID");
        });

        modelBuilder.Entity<Mailbox>(entity =>
        {
            entity.HasKey(e => e.MailboxId).HasName("PK__Mailboxe__A754632D55F1798A");
        });

        modelBuilder.Entity<MailboxWord>(entity =>
        {
            entity.HasKey(e => e.MailboxWordId).HasName("PK__MailboxW__D0D6BB7D56D26C8D");

            entity.HasIndex(e => new { e.MailboxId, e.WordId }, "UQ_Mailbox_Word").IsUnique();

            entity.HasOne(d => d.Mailbox).WithMany(p => p.MailboxWords)
                .HasForeignKey(d => d.MailboxId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__MailboxWo__Mailb__40F9A68C");

            entity.HasOne(d => d.Word).WithMany(p => p.MailboxWords)
                .HasForeignKey(d => d.WordId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__MailboxWo__WordI__41EDCAC5");
        });

        modelBuilder.Entity<Package>(entity =>
        {
            entity.Property(e => e.PackageId).HasColumnName("PackageID");
            entity.Property(e => e.PackageDescription).HasMaxLength(500);
            entity.Property(e => e.PackageName).HasMaxLength(50);
            entity.Property(e => e.ParentId).HasColumnName("ParentID");
            entity.Property(e => e.Price).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.Parent).WithMany(p => p.InverseParent)
                .HasForeignKey(d => d.ParentId)
                .HasConstraintName("FK_Packages_ParentID");
        });

        modelBuilder.Entity<PackageHistory>(entity =>
        {
            entity.HasKey(e => new { e.PackageId, e.UserId, e.ExpirationDate });

            entity.ToTable("PackageHistory");

            entity.Property(e => e.PackageId).HasColumnName("PackageID");
            entity.Property(e => e.UserId).HasColumnName("UserID");
            entity.Property(e => e.ExpirationDate).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.Package).WithMany(p => p.PackageHistories)
                .HasForeignKey(d => d.PackageId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PackageHistory_PackageID");

            entity.HasOne(d => d.User).WithMany(p => p.PackageHistories)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PackageHistory_UserID");
        });

        modelBuilder.Entity<PlaySession>(entity =>
        {
            entity.HasKey(e => e.SessionsId);

            entity.Property(e => e.SessionsId).HasColumnName("SessionsID");
            entity.Property(e => e.ActivityDate)
                .HasDefaultValueSql("(CONVERT([date],getdate()))")
                .HasColumnType("date");

            entity.Property(e => e.Score).IsRequired();
            entity.Property(e => e.Duration).HasColumnType("time").IsRequired();
            entity.Property(e => e.StartTime).HasColumnType("time").IsRequired();
            entity.Property(e => e.EndTime).HasColumnType("time").IsRequired();

            entity.Property(e => e.GameId).HasColumnName("GameID");
            entity.Property(e => e.PlayerId).HasColumnName("PlayerID");

            entity.HasOne(d => d.Game).WithMany(p => p.PlaySessions)
                .HasForeignKey(d => d.GameId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PlaySessions_GameID");

            entity.HasOne(d => d.Player).WithMany(p => p.PlaySessions)
                .HasForeignKey(d => d.PlayerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PlaySessions_PlayerID");
        });

        modelBuilder.Entity<Player>(entity =>
        {
            entity.HasIndex(e => e.PlayerPassword, "UQ__Players__AC7B7292B2624C8B").IsUnique();

            entity.Property(e => e.PlayerId).HasColumnName("PlayerID");
            entity.Property(e => e.IsActivePlayer).HasDefaultValue(false);
            entity.Property(e => e.LastGameId).HasColumnName("LastGameID");
            entity.Property(e => e.PlayerName).HasMaxLength(50);
            entity.Property(e => e.PlayerPassword).HasMaxLength(255);
            entity.Property(e => e.ProfilePicture)
                .HasMaxLength(225)
                .IsUnicode(false);
            entity.Property(e => e.UserId).HasColumnName("UserID");

            entity.HasOne(d => d.LastGame).WithMany(p => p.Players)
                .HasForeignKey(d => d.LastGameId)
                .HasConstraintName("FK_Players_GameID");

            entity.HasOne(d => d.User).WithMany(p => p.Players)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Players_UserID");
        });

        modelBuilder.Entity<PlayerGameAccess>(entity =>
        {
            entity.HasKey(e => e.AccessId);

            entity.ToTable("PlayerGameAccess");

            entity.HasIndex(e => new { e.PlayerId, e.GameId, e.MaxLevel, e.MinLevel, e.IsInOrder }, "UQ_PlayerGameAccess_AllFields").IsUnique();

            entity.Property(e => e.AccessId).HasColumnName("AccessID");
            entity.Property(e => e.GameId).HasColumnName("GameID");
            entity.Property(e => e.IsInOrder).HasDefaultValue(false);
            entity.Property(e => e.PlayerId).HasColumnName("PlayerID");

            entity.HasOne(d => d.Game).WithMany(p => p.PlayerGameAccesses)
                .HasForeignKey(d => d.GameId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PlayerGameAccess_GameID");

            entity.HasOne(d => d.Player).WithMany(p => p.PlayerGameAccesses)
                .HasForeignKey(d => d.PlayerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PlayerGameAccess_PlayerID");
        });

        modelBuilder.Entity<TemporaryRegistration>(entity =>
        {
            entity.HasKey(e => e.RegisteredId);

            entity.HasIndex(e => e.Phone, "UQ__Temporar__5C7E359E45BFA179").IsUnique();

            entity.HasIndex(e => e.Email, "UQ__Temporar__A9D1053420F9C53C").IsUnique();

            entity.Property(e => e.RegisteredId).HasColumnName("RegisteredID");
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.FirstName).HasMaxLength(30);
            entity.Property(e => e.LastName).HasMaxLength(30);
            entity.Property(e => e.Phone).HasMaxLength(10);
            entity.Property(e => e.ReceiveEmails).HasDefaultValue(false);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(e => e.Phone, "UQ__Users__5C7E359EA14C29D7").IsUnique();

            entity.HasIndex(e => e.ManagerPassword, "UQ__Users__8368B07E59956C7A").IsUnique();

            entity.HasIndex(e => e.SubscriptionPrefix, "UQ__Users__87909B15FD356794").IsUnique();

            entity.HasIndex(e => e.Email, "UQ__Users__A9D105342FBE4E00").IsUnique();

            entity.Property(e => e.UserId).HasColumnName("UserID");
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.FirstName).HasMaxLength(30);
            entity.Property(e => e.LastName).HasMaxLength(30);
            entity.Property(e => e.ManagerPassword).HasMaxLength(255);
            entity.Property(e => e.Phone).HasMaxLength(10);
            entity.Property(e => e.ReceiveEmails).HasDefaultValue(false);
            entity.Property(e => e.SubscriptionPrefix).HasMaxLength(255);
        });

        modelBuilder.Entity<UserPackage>(entity =>
        {
            entity.HasKey(e => new { e.PackageId, e.UserId, e.StartDate });

            entity.Property(e => e.PackageId).HasColumnName("PackageID");
            entity.Property(e => e.UserId).HasColumnName("UserID");
            entity.Property(e => e.StartDate).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.Package).WithMany(p => p.UserPackages)
                .HasForeignKey(d => d.PackageId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UserPackages_PackageID");

            entity.HasOne(d => d.User).WithMany(p => p.UserPackages)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UserPackages_UserID");
        });

        modelBuilder.Entity<Word>(entity =>
        {
            entity.HasKey(e => e.WordId).HasName("PK__Words__2C20F0668DD36163");

            entity.HasIndex(e => e.WordText, "UQ_WordText").IsUnique();

            entity.Property(e => e.WordText).HasMaxLength(255);
        });

        modelBuilder.Entity<GetGameHierarchy>().HasNoKey();
        modelBuilder.Entity<AccessibleGameDto>().HasNoKey();

        base.OnModelCreating(modelBuilder);
        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
