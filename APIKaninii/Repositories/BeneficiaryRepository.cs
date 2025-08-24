using APIKanini.Models;
using APIKaninii.Data;
using APIKaninii.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace APIKaninii.Repositories
{
    public class BeneficiaryRepository : GenericRepository<Beneficiary>, IBeneficiaryRepository
    {
        public BeneficiaryRepository(CharityDbContext context) : base(context) { }

        public async Task<IEnumerable<Beneficiary>> GetActiveAsync()
        {
            return await _dbSet.Where(b => b.IsActive).ToListAsync();
        }

        public async Task<IEnumerable<Beneficiary>> SearchAsync(string? query = null)
        {
            IQueryable<Beneficiary> q = _dbSet;

            if (!string.IsNullOrEmpty(query))
                q = q.Where(b => b.Name.Contains(query) || b.Type.Contains(query));

            return await q.ToListAsync();
        }

        public async Task<int> GetCampaignsCountAsync(int beneficiaryId)
        {
            var beneficiary = await _dbSet.Include(b => b.Campaigns)
                                          .FirstOrDefaultAsync(b => b.Id == beneficiaryId);

            return beneficiary?.Campaigns.Count ?? 0;
        }

        public async Task<IEnumerable<(Beneficiary Beneficiary, int CampaignCount)>> GetTopBeneficiariesByCampaignsAsync(int topN = 10)
        {
            var data = await _dbSet
                .Select(b => new
                {
                    Beneficiary = b,
                    CampaignCount = b.Campaigns.Count
                })
                .OrderByDescending(x => x.CampaignCount)
                .Take(topN)
                .ToListAsync();

            // Convert to tuple after fetching from database
            return data.Select(x => (x.Beneficiary, x.CampaignCount));
        }

    }
}
