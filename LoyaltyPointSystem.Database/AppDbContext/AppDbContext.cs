using Microsoft.EntityFrameworkCore;

namespace LoyaltyPointSystem.Database.AppDbContext;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Account> Accounts { get; set; }

    public virtual DbSet<Redemption> Redemptions { get; set; }

    public virtual DbSet<RedemptionStatusHistory> RedemptionStatusHistories { get; set; }

    public virtual DbSet<RewardItem> RewardItems { get; set; }

    public virtual DbSet<Rule> Rules { get; set; }

    public virtual DbSet<System> Systems { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Account>(entity =>
        {
            entity.HasQueryFilter(e => e.DeletedAt == null);

            entity.HasKey(e => e.Id).HasName("PK__Accounts__3214EC07662D0E0E");

            entity.HasIndex(e => e.ExternalUserId, "UQ_ExternalUserId").IsUnique();

            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysdatetimeoffset())");
            entity.Property(e => e.ExternalUserId).HasMaxLength(100);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("(sysdatetimeoffset())");

            entity.HasOne(d => d.System).WithMany(p => p.Accounts)
                .HasForeignKey(d => d.SystemId)
                .HasConstraintName("FK_Accounts_Systems");
        });

        modelBuilder.Entity<Redemption>(entity =>
        {
            entity.HasQueryFilter(e => e.DeletedAt == null);

            entity.HasKey(e => e.Id).HasName("PK__Redempti__3214EC072782A25A");

            entity.HasIndex(e => new { e.SystemId, e.AccountId, e.CreatedAt }, "IX_Redemptions_UserHistory")
                .IsDescending(false, false, true);

            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysdatetimeoffset())");
            entity.Property(e => e.ExternalUserId).HasMaxLength(100);
            entity.Property(e => e.RewardType).HasMaxLength(50);
            entity.Property(e => e.Status).HasMaxLength(50);
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("(sysdatetimeoffset())");

            entity.HasOne(d => d.Account).WithMany(p => p.Redemptions)
                .HasForeignKey(d => d.AccountId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Redemptions_Accounts");

            entity.HasOne(d => d.Reward).WithMany(p => p.Redemptions)
                .HasForeignKey(d => d.RewardId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Redemptions_RewardItems");

            entity.HasOne(d => d.System).WithMany(p => p.Redemptions)
                .HasForeignKey(d => d.SystemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Redemptions_Systems");
        });

        modelBuilder.Entity<RedemptionStatusHistory>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Redempti__3214EC077747C2F5");

            entity.ToTable("RedemptionStatusHistory");

            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.ChangedBy).HasMaxLength(100);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysdatetimeoffset())");
            entity.Property(e => e.NewStatus).HasMaxLength(50);
            entity.Property(e => e.OldStatus).HasMaxLength(50);

            entity.HasOne(d => d.Redemption).WithMany(p => p.RedemptionStatusHistories)
                .HasForeignKey(d => d.RedemptionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StatusHistory_Redemptions");

            entity.HasOne(d => d.System).WithMany(p => p.RedemptionStatusHistories)
                .HasForeignKey(d => d.SystemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StatusHistory_Systems");
        });

        modelBuilder.Entity<RewardItem>(entity =>
        {
            entity.HasQueryFilter(e => e.DeletedAt == null);

            entity.HasKey(e => e.Id).HasName("PK__RewardIt__3214EC07449023A4");

            entity.HasIndex(e => new { e.SystemId, e.ItemId, e.IsActive }, "IX_RewardItems_TenantLookup")
                .HasFilter("([DeletedAt] IS NULL)");

            entity.HasIndex(e => e.ItemId, "UQ_ExternalItem").IsUnique();

            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysdatetimeoffset())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.ItemCategory).HasMaxLength(100);
            entity.Property(e => e.ItemId).HasMaxLength(100);
            entity.Property(e => e.ItemName).HasMaxLength(255);
            entity.Property(e => e.RewardType).HasMaxLength(50);
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("(sysdatetimeoffset())");

            entity.HasOne(d => d.System).WithMany(p => p.RewardItems)
                .HasForeignKey(d => d.SystemId)
                .HasConstraintName("FK_RewardItems_Systems");
        });

        modelBuilder.Entity<Rule>(entity =>
        {
            entity.HasQueryFilter(e => e.DeletedAt == null);

            entity.HasKey(e => e.Id).HasName("PK__Rules__3214EC07B10A0A73");

            entity.HasIndex(e => new { e.SystemId, e.EventKey, e.IsActive }, "IX_EarningRules_TenantSearch")
                .HasFilter("([DeletedAt] IS NULL)");

            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.CalcType).HasMaxLength(20);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysdatetimeoffset())");
            entity.Property(e => e.EventKey).HasMaxLength(100);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.RuleValue).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("(sysdatetimeoffset())");

            entity.HasOne(d => d.System).WithMany(p => p.Rules)
                .HasForeignKey(d => d.SystemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EarningRules_Systems");
        });

        modelBuilder.Entity<System>(entity =>
        {
            entity.HasQueryFilter(e => e.DeletedAt == null);

            entity.HasKey(e => e.Id).HasName("PK__Systems__3214EC07D9CF3088");

            entity.HasIndex(e => e.SystemCode, "UQ_SystemCode").IsUnique();

            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysdatetimeoffset())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.SystemCode).HasMaxLength(50);
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("(sysdatetimeoffset())");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}