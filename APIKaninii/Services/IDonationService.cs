using APIKaninii.DTOs;
using APIKaninii.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace APIKaninii.Services
{
    public interface IDonationService
    {
        /// <summary>
        /// Create a donation (returns a DonationDto for responses).
        /// Note: Accepts primitive parameters to avoid inventing new DTOs.
        /// </summary>
        Task<DonationDto> CreateAsync(int donorId, int campaignId, decimal amount, DonationMode mode = DonationMode.Online, bool isAnonymous = false, string? note = null);

        Task<IEnumerable<DonationDto>> GetByCampaignIdAsync(int campaignId);
        Task<IEnumerable<DonationDto>> GetByDonorIdAsync(int donorId);

        Task<decimal> GetTotalDonationsAsync();
        Task<int> GetDonationCountAsync();
    }
}
