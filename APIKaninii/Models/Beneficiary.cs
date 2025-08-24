using APIKaninii.Models;
using System.ComponentModel.DataAnnotations;

namespace APIKanini.Models;

public class Beneficiary
{
    public int Id { get; set; }

    [Required, MaxLength(140)]
    public string Name { get; set; } = default!;

    [Required, MaxLength(60)]
    public string Type { get; set; } = "Individual"; // e.g., Individual, NGO, School, Hospital

    [EmailAddress, MaxLength(160)]
    public string? ContactEmail { get; set; }

    [MaxLength(80)]
    public string? City { get; set; }

    public bool IsActive { get; set; } = true;

    // Many-to-Many: Campaigns supporting this Beneficiary
    public ICollection<Campaign> Campaigns { get; set; } = new List<Campaign>();
}
