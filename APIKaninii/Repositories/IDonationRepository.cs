using APIKaninii.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace APIKaninii.Repositories
{
    public interface IDonationRepository : IGenericRepository<Donation>
    {
        Task<IEnumerable<Donation>> GetByCampaignIdAsync(int campaignId);
        Task<IEnumerable<Donation>> GetByDonorIdAsync(int donorId);

        Task<IEnumerable<Donation>> SearchAsync(
            int? campaignId = null,
            int? donorId = null,
            DateTime? from = null,
            DateTime? to = null,
            decimal? minAmount = null,
            decimal? maxAmount = null);

        Task<decimal> GetTotalDonationsAsync();
        Task<int> GetDonationCountAsync();
    }
}
