using APIKaninii.Models;
using System.ComponentModel.DataAnnotations;

namespace APIKaninii.Models;

public enum DonationMode
{
    Online,
    Cash,
    BankTransfer,
    UPI,
    InKind // items like clothes, food, etc.
}

public class Donation
{
    public int Id { get; set; }

    public int DonorId { get; set; }
    public Donor Donor { get; set; } = default!;

    public int CampaignId { get; set; }
    public Campaign Campaign { get; set; } = default!;

    [Range(0, 1_000_000)]
    public decimal Amount { get; set; }

    public DonationMode Mode { get; set; } = DonationMode.Online;

    public bool IsAnonymous { get; set; } = false;

    [MaxLength(500)]
    public string? Note { get; set; }

    public DateTime DonatedAt { get; set; } = DateTime.UtcNow;
}
