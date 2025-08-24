using APIKanini.Models;
using APIKaninii.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace APIKaninii.Repositories
{
    public interface IBeneficiaryRepository : IGenericRepository<Beneficiary>
    {
        Task<IEnumerable<Beneficiary>> GetActiveAsync();
        Task<IEnumerable<Beneficiary>> SearchAsync(string? query = null);

        Task<int> GetCampaignsCountAsync(int beneficiaryId);

        Task<IEnumerable<(Beneficiary Beneficiary, int CampaignCount)>> GetTopBeneficiariesByCampaignsAsync(int topN = 10);
    }
}
