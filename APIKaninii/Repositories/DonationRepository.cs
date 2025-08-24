using APIKaninii.Data;
using APIKaninii.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace APIKaninii.Repositories
{
    public class DonationRepository : GenericRepository<Donation>, IDonationRepository
    {
        public DonationRepository(CharityDbContext context) : base(context) { }

        public async Task<IEnumerable<Donation>> GetByCampaignIdAsync(int campaignId)
        {
            return await _dbSet
                .Include(d => d.Donor)
                .Include(d => d.Campaign)
                .Where(d => d.CampaignId == campaignId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Donation>> GetByDonorIdAsync(int donorId)
        {
            return await _dbSet
                .Include(d => d.Donor)
                .Include(d => d.Campaign)
                .Where(d => d.DonorId == donorId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Donation>> SearchAsync(
            int? campaignId = null,
            int? donorId = null,
            DateTime? from = null,
            DateTime? to = null,
            decimal? minAmount = null,
            decimal? maxAmount = null)
        {
            IQueryable<Donation> q = _dbSet.Include(d => d.Donor).Include(d => d.Campaign);

            if (campaignId.HasValue)
                q = q.Where(d => d.CampaignId == campaignId.Value);

            if (donorId.HasValue)
                q = q.Where(d => d.DonorId == donorId.Value);

            if (from.HasValue)
                q = q.Where(d => d.DonatedAt >= from.Value);

            if (to.HasValue)
                q = q.Where(d => d.DonatedAt <= to.Value);

            if (minAmount.HasValue)
                q = q.Where(d => d.Amount >= minAmount.Value);

            if (maxAmount.HasValue)
                q = q.Where(d => d.Amount <= maxAmount.Value);

            return await q.ToListAsync();
        }

        public async Task<decimal> GetTotalDonationsAsync()
        {
            return await _dbSet.SumAsync(d => d.Amount);
        }

        public async Task<int> GetDonationCountAsync()
        {
            return await _dbSet.CountAsync();
        }
    }
}
