using APIKanini.Models;
using APIKaninii.Models;
using APIKaninii.Models;
using Microsoft.EntityFrameworkCore;

namespace APIKaninii.Data;

public class CharityDbContext : DbContext
{
    public CharityDbContext(DbContextOptions<CharityDbContext> options) : base(options) { }

    public DbSet<Donor> Donors => Set<Donor>();
    public DbSet<Campaign> Campaigns => Set<Campaign>();
    public DbSet<Beneficiary> Beneficiaries => Set<Beneficiary>();
    public DbSet<Donation> Donations => Set<Donation>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // precision for money
        modelBuilder.Entity<Campaign>().Property(c => c.GoalAmount).HasPrecision(18, 2);
        modelBuilder.Entity<Donation>().Property(d => d.Amount).HasPrecision(18, 2);

        // Donor (1) —— (many) Campaign.CreatedByDonor
        modelBuilder.Entity<Campaign>()
            .HasOne(c => c.CreatedByDonor)
            .WithMany(d => d.CampaignsCreated)
            .HasForeignKey(c => c.CreatedByDonorId)
            .OnDelete(DeleteBehavior.Restrict);

        // Campaign (1) —— (many) Donation
        modelBuilder.Entity<Donation>()
            .HasOne(d => d.Campaign)
            .WithMany(c => c.Donations)
            .HasForeignKey(d => d.CampaignId)
            .OnDelete(DeleteBehavior.Cascade);

        // Donor (1) —— (many) Donation
        modelBuilder.Entity<Donation>()
            .HasOne(d => d.Donor)
            .WithMany(u => u.Donations)
            .HasForeignKey(d => d.DonorId)
            .OnDelete(DeleteBehavior.Cascade);

        // Campaign (*) —— (*) Beneficiary (explicit join table name)
        modelBuilder.Entity<Campaign>()
            .HasMany(c => c.Beneficiaries)
            .WithMany(b => b.Campaigns)
            .UsingEntity<Dictionary<string, object>>(
                "CampaignBeneficiaries",
                l => l.HasOne<Beneficiary>().WithMany().HasForeignKey("BeneficiaryId").OnDelete(DeleteBehavior.Cascade),
                r => r.HasOne<Campaign>().WithMany().HasForeignKey("CampaignId").OnDelete(DeleteBehavior.Cascade),
                je =>
                {
                    je.HasKey("CampaignId", "BeneficiaryId");
                    je.ToTable("CampaignBeneficiaries");
                });

        // Enum as string for readability
        modelBuilder.Entity<Donation>()
            .Property(d => d.Mode)
            .HasConversion<string>()
            .HasMaxLength(40);

        // ---------- Seed Data (Ids must be fixed) ----------
        var donor1 = new Donor { Id = 1, FullName = "Asha Verma", Email = "asha@donors.org", Phone = "9999990001", IsVerified = true, CreatedAt = new DateTime(2025, 1, 10) };
        var donor2 = new Donor { Id = 2, FullName = "Rahul Menon", Email = "rahul@donors.org", Phone = "9999990002", IsVerified = false, CreatedAt = new DateTime(2025, 2, 5) };

        var ben1 = new Beneficiary { Id = 1, Name = "Green Roots NGO", Type = "NGO", ContactEmail = "contact@greenroots.org", City = "Bengaluru", IsActive = true };
        var ben2 = new Beneficiary { Id = 2, Name = "St. Mary’s School", Type = "School", ContactEmail = "info@stmaryschool.edu", City = "Chennai", IsActive = true };
        var ben3 = new Beneficiary { Id = 3, Name = "Flood Relief Village A", Type = "Community", ContactEmail = null, City = "Cuttack", IsActive = true };

        var camp1 = new Campaign
        {
            Id = 1,
            Title = "Flood Relief 2025",
            Description = "Emergency supplies, food, and medical aid.",
            GoalAmount = 500000m,
            StartDate = new DateTime(2025, 7, 1),
            EndDate = new DateTime(2025, 9, 30),
            CreatedByDonorId = 1
        };

        var camp2 = new Campaign
        {
            Id = 2,
            Title = "Back-To-School Kits",
            Description = "School bags, books, and uniforms for underprivileged kids.",
            GoalAmount = 200000m,
            StartDate = new DateTime(2025, 6, 15),
            EndDate = new DateTime(2025, 8, 31),
            CreatedByDonorId = 2
        };

        var don1 = new Donation
        {
            Id = 1,
            DonorId = 1,
            CampaignId = 1,
            Amount = 15000m,
            Mode = DonationMode.UPI,
            IsAnonymous = false,
            Note = "Stay strong!",
            DonatedAt = new DateTime(2025, 7, 5, 10, 30, 0, DateTimeKind.Utc)
        };

        var don2 = new Donation
        {
            Id = 2,
            DonorId = 2,
            CampaignId = 1,
            Amount = 25000m,
            Mode = DonationMode.BankTransfer,
            IsAnonymous = true,
            Note = "For medical needs",
            DonatedAt = new DateTime(2025, 7, 10, 9, 0, 0, DateTimeKind.Utc)
        };

        var don3 = new Donation
        {
            Id = 3,
            DonorId = 2,
            CampaignId = 2,
            Amount = 5000m,
            Mode = DonationMode.Online,
            IsAnonymous = false,
            Note = null,
            DonatedAt = new DateTime(2025, 7, 20, 14, 45, 0, DateTimeKind.Utc)
        };
        var admin = new Donor
        {
            Id = 3,
            FullName = "Admin User",
            Email = "admin@kaninii.org",
            Phone = "9999990003",
            IsVerified = true,
            CreatedAt = DateTime.UtcNow
        };
        modelBuilder.Entity<Donor>().HasData(donor1, donor2, admin);
       
        modelBuilder.Entity<Beneficiary>().HasData(ben1, ben2, ben3);
        modelBuilder.Entity<Campaign>().HasData(camp1, camp2);
        modelBuilder.Entity<Donation>().HasData(don1, don2, don3);

        // Seed Many-to-Many links (join rows)
        modelBuilder.Entity("CampaignBeneficiaries").HasData(
            new { CampaignId = 1, BeneficiaryId = 1 },
            new { CampaignId = 1, BeneficiaryId = 3 },
            new { CampaignId = 2, BeneficiaryId = 2 }
        );
    }
}
