using APIKaninii.Data;
using APIKaninii.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace APIKaninii.Repositories
{
    public class DonorRepository : GenericRepository<Donor>, IDonorRepository
    {
        public DonorRepository(CharityDbContext context) : base(context) { }

        public async Task<Donor?> GetByIdWithDetailsAsync(int id)
        {
            return await _dbSet
                .Include(d => d.CampaignsCreated)
                .Include(d => d.Donations)
                .FirstOrDefaultAsync(d => d.Id == id);
        }

        public async Task<Donor?> GetByEmailAsync(string email)
        {
            return await _dbSet.FirstOrDefaultAsync(d => d.Email == email);
        }

        public async Task<IEnumerable<Donor>> SearchAsync(string? query = null)
        {
            IQueryable<Donor> q = _dbSet;

            if (!string.IsNullOrEmpty(query))
                q = q.Where(d => d.FullName.Contains(query) || d.Email.Contains(query));

            return await q.ToListAsync();
        }

        public async Task<decimal> GetTotalDonatedAsync(int donorId)
        {
            return await _context.Donations
                .Where(d => d.DonorId == donorId)
                .SumAsync(d => d.Amount);
        }

        public async Task<int> GetDonationCountAsync(int donorId)
        {
            return await _context.Donations
                .CountAsync(d => d.DonorId == donorId);
        }

        public async Task<IEnumerable<(Donor Donor, decimal TotalDonated)>> GetTopDonorsAsync(int topN = 10)
        {
            var data = await _dbSet
                .Select(d => new
                {
                    Donor = d,
                    Total = d.Donations.Sum(x => x.Amount)
                })
                .OrderByDescending(x => x.Total)
                .Take(topN)
                .ToListAsync();

            // Convert to tuple after fetching from database
            return data.Select(x => (x.Donor, x.Total));
        }

    }
}
