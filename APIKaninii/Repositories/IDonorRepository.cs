using APIKaninii.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace APIKaninii.Repositories
{
    public interface IDonorRepository : IGenericRepository<Donor>
    {
        /// <summary>
        /// Include donations and campaigns created.
        /// </summary>
        Task<Donor?> GetByIdWithDetailsAsync(int id);

        Task<Donor?> GetByEmailAsync(string email);

        Task<IEnumerable<Donor>> SearchAsync(string? query = null);

        Task<decimal> GetTotalDonatedAsync(int donorId);

        Task<int> GetDonationCountAsync(int donorId);

        /// <summary>
        /// Returns top donors with total donated amount (donor + total).
        /// </summary>
        Task<IEnumerable<(Donor Donor, decimal TotalDonated)>> GetTopDonorsAsync(int topN = 10);
    }
}
