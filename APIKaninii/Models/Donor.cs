using System.ComponentModel.DataAnnotations;

namespace APIKaninii.Models;

public class Donor
{
    public int Id { get; set; }

    [Required, MaxLength(120)]
    public string FullName { get; set; } = default!;

    [Required, EmailAddress, MaxLength(160)]
    public string Email { get; set; } = default!;

    [Phone, MaxLength(20)]
    public string? Phone { get; set; }

    public bool IsVerified { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Relationships
    public ICollection<Campaign> CampaignsCreated { get; set; } = new List<Campaign>();
    public ICollection<Donation> Donations { get; set; } = new List<Donation>();
}
