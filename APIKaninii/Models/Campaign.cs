using APIKanini.Models;
using APIKaninii.Models;
using System.ComponentModel.DataAnnotations;

namespace APIKaninii.Models;

public class Campaign
{
    public int Id { get; set; }

    [Required, MaxLength(140)]
    public string Title { get; set; } = default!;

    [MaxLength(2000)]
    public string? Description { get; set; }

    public decimal GoalAmount { get; set; }
    public DateTime StartDate { get; set; } = DateTime.UtcNow.Date;
    public DateTime? EndDate { get; set; }

    // Creator (Donor) — one Donor can create many Campaigns
    public int CreatedByDonorId { get; set; }
    public Donor CreatedByDonor { get; set; } = default!;

    // Many-to-Many: Campaign ⇄ Beneficiary
    public ICollection<Beneficiary> Beneficiaries { get; set; } = new List<Beneficiary>();

    // One-to-Many: Campaign ⇄ Donation
    public ICollection<Donation> Donations { get; set; } = new List<Donation>();
}
