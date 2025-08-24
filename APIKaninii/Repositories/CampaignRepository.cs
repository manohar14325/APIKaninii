using APIKaninii.Data;
using APIKaninii.Models;
using Microsoft.EntityFrameworkCore;

namespace APIKaninii.Repositories
{
    public class CampaignRepository : GenericRepository<Campaign>, ICampaignRepository
    {
        public CampaignRepository(CharityDbContext context) : base(context) { }

        public async Task<Campaign?> GetByIdWithDetailsAsync(int id)
        {
            return await _dbSet
                .Include(c => c.CreatedByDonor)
                .Include(c => c.Beneficiaries)
                .Include(c => c.Donations)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<IEnumerable<Campaign>> SearchAsync(
            string? query = null,
            DateTime? from = null,
            DateTime? to = null,
            decimal? minGoal = null,
            decimal? maxGoal = null,
            bool? activeOnly = null)
        {
            IQueryable<Campaign> q = _dbSet.Include(c => c.Beneficiaries).Include(c => c.Donations);

            if (!string.IsNullOrEmpty(query))
                q = q.Where(c => c.Title.Contains(query) || c.Description.Contains(query));

            if (from.HasValue)
                q = q.Where(c => c.StartDate >= from.Value);

            if (to.HasValue)
                q = q.Where(c => c.EndDate <= to.Value);

            if (minGoal.HasValue)
                q = q.Where(c => c.GoalAmount >= minGoal.Value);

            if (maxGoal.HasValue)
                q = q.Where(c => c.GoalAmount <= maxGoal.Value);

            if (activeOnly.HasValue && activeOnly.Value)
                q = q.Where(c => c.EndDate == null || c.EndDate >= DateTime.UtcNow);

            return await q.ToListAsync();
        }

        public async Task<decimal> GetCollectedAmountAsync(int campaignId)
        {
            return await _context.Donations
                .Where(d => d.CampaignId == campaignId)
                .SumAsync(d => d.Amount);
        }

        public async Task<int> GetDonationCountAsync(int campaignId)
        {
            return await _context.Donations
                .CountAsync(d => d.CampaignId == campaignId);
        }

        public async Task<IEnumerable<Campaign>> GetTopCampaignsByCollectedAmountAsync(int topN = 5)
        {
            return await _dbSet
                .Include(c => c.Donations)
                .OrderByDescending(c => c.Donations.Sum(d => d.Amount))
                .Take(topN)
                .ToListAsync();
        }
    }
}
