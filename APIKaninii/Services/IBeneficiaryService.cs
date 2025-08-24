using APIKanini.Models;
using APIKaninii.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace APIKaninii.Services
{
    public interface IBeneficiaryService
    {
        Task<IEnumerable<Beneficiary>> GetActiveAsync();
        Task<IEnumerable<Beneficiary>> SearchAsync(string? q = null);
        Task<Beneficiary?> GetByIdAsync(int id);
        Task<Beneficiary> CreateAsync(Beneficiary beneficiary);
        Task<Beneficiary?> UpdateAsync(int id, Beneficiary beneficiary);
        Task<bool> DeleteAsync(int id);

        Task<int> GetCampaignsCountAsync(int beneficiaryId);
    }
}
