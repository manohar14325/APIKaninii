using APIKaninii.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace APIKaninii.Repositories
{
    public interface ICampaignRepository : IGenericRepository<Campaign>
    {
        /// <summary>
        /// Get campaign including CreatedByDonor, Beneficiaries and Donations.
        /// </summary>
        Task<Campaign?> GetByIdWithDetailsAsync(int id);

        /// <summary>
        /// Search campaigns by title/description and filters.
        /// </summary>
        Task<IEnumerable<Campaign>> SearchAsync(
            string? query = null,
            DateTime? from = null,
            DateTime? to = null,
            decimal? minGoal = null,
            decimal? maxGoal = null,
            bool? activeOnly = null);

        /// <summary>
        /// Sum of donations for a campaign.
        /// </summary>
        Task<decimal> GetCollectedAmountAsync(int campaignId);

        /// <summary>
        /// Number of donations for a campaign.
        /// </summary>
        Task<int> GetDonationCountAsync(int campaignId);

        /// <summary>
        /// Top campaigns ordered by collected amount.
        /// </summary>
        Task<IEnumerable<Campaign>> GetTopCampaignsByCollectedAmountAsync(int topN = 5);
    }
}
