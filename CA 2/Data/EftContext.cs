using Microsoft.EntityFrameworkCore;
using CA_2.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace CA_2.Data;

public class EftContext(DbContextOptions<EftContext> options) : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Quest> Quests => Set<Quest>();
    
    public DbSet<QuestObjective> QuestObjectives => Set<QuestObjective>();
    
    public DbSet<PlayerQuestProgress> PlayerQuestProgress => Set<PlayerQuestProgress>();
    
    // Hideout catalogue
    public DbSet<HideoutStation> HideoutStations => Set<HideoutStation>();
    public DbSet<HideoutUpgrade> HideoutUpgrades => Set<HideoutUpgrade>();
    public DbSet<HideoutRequirements> HideoutRequirements => Set<HideoutRequirements>();
    public DbSet<PlayerHideoutProgress> PlayerHideoutProgress => Set<PlayerHideoutProgress>();
    
    // Quest unlock service and reputation
    public DbSet<QuestUnlock> QuestUnlocks => Set<QuestUnlock>();
    public DbSet<QuestReputationReward> QuestReputationRewards => Set<QuestReputationReward>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder); // Used to configure tables for items below

        modelBuilder.Entity<Quest>()
            .Property(q => q.Id)
            .ValueGeneratedNever();

        modelBuilder.Entity<Quest>()
            .HasMany(q => q.Objectives)
            .WithOne(o => o.Quest)
            .HasForeignKey(o => o.QuestId);

        modelBuilder.Entity<Quest>()
            .HasIndex(q => q.GameId);
        
        modelBuilder.Entity<PlayerQuestProgress>()
            .HasOne(p => p.Quest)
            .WithMany()
            .HasForeignKey(p => p.QuestId);

        modelBuilder.Entity<PlayerQuestProgress>()
            .HasIndex(p => new { p.UserId, p.QuestId }) // Ensures player's cannot have duplicate progress for one task
            .IsUnique();
        
        // Station Configuration
        modelBuilder.Entity<HideoutStation>()
            .Property(s => s.Id)
            // Ids include 0 so we cant let Postgres generate them
            .ValueGeneratedNever();
        
        modelBuilder.Entity<HideoutStation>()
            .HasMany(s => s.Upgrades)
            .WithOne(u => u.Station)
            .HasForeignKey(u => u.StationId)
            .OnDelete(DeleteBehavior.Cascade);
        
        // Upgrade Config
        modelBuilder.Entity<HideoutUpgrade>()
            .Property(u => u.Id)
            .ValueGeneratedNever();
        
        // Station cannot have two definitions for the same level
        modelBuilder.Entity<HideoutUpgrade>()
            .HasIndex(u => new { u.StationId, u.Level })
            .IsUnique();
        
        // Every upgrade has multiple requirements
        modelBuilder.Entity<HideoutUpgrade>()
            .HasMany(u => u.Requirements)
            .WithOne(r => r.Upgrade)
            .HasForeignKey(r => r.UpgradeId)
            .OnDelete(DeleteBehavior.Cascade);
        
        //Requirement config
        modelBuilder.Entity<HideoutRequirements>()
            .HasIndex(r => new {r.UpgradeId, r.SourceId})
            .IsUnique();
        
        // Player Progress config
        modelBuilder.Entity<PlayerHideoutProgress>()
            .HasOne(p => p.Station)
            .WithMany(s => s.PlayerProgress)
            .HasForeignKey(p => p.StationId)
            .OnDelete(DeleteBehavior.Restrict);

        // Connect progress ownership to Identity.
        modelBuilder.Entity<PlayerHideoutProgress>()
            .HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(p => p.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // A player can only have one progress record per station.
        modelBuilder.Entity<PlayerHideoutProgress>()
            .HasIndex(p => new { p.UserId, p.StationId })
            .IsUnique();

        // CurrentLevel must never be negative.
        modelBuilder.Entity<PlayerHideoutProgress>()
            .ToTable(t => t.HasCheckConstraint(
                "CK_PlayerHideoutProgress_CurrentLevel",
                "\"CurrentLevel\" >= 0"
            ));
        
        // Quest unlock
        modelBuilder.Entity<QuestUnlock>()
            .HasOne(u => u.Quest)
            .WithMany(q => q.Unlocks)
            .HasForeignKey(u => u.QuestId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<QuestUnlock>()
            .HasIndex(u => new { u.QuestId, u.ItemId })
            .IsUnique();
        
        // Reputation
        modelBuilder.Entity<QuestReputationReward>()
            .HasOne(r => r.Quest)
            .WithMany(q => q.ReputationRewards)
            .HasForeignKey(r => r.QuestId)
            .OnDelete(DeleteBehavior.Cascade);

        // A quest has one reputation change
        modelBuilder.Entity<QuestReputationReward>()
            .HasIndex(r => new { r.QuestId, r.TraderId })
            .IsUnique();

        // PostgreSQL decimal precision
        modelBuilder.Entity<QuestReputationReward>()
            .Property(r => r.ReputationChange)
            .HasPrecision(8, 4);
    }
}