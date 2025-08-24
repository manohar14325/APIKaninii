using APIKaninii.DTOs;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace APIKaninii.Services
{
    public interface ICampaignService
    {
        Task<(IEnumerable<CampaignDto> Items, int TotalCount)> GetAllPagedAsync(int pageIndex = 0, int pageSize = 20);
        Task<CampaignDto?> GetByIdAsync(int id);
        Task<CampaignDto> CreateAsync(CampaignDto dto, int createdByDonorId);
        Task<CampaignDto?> UpdateAsync(int id, CampaignDto dto);
        Task<bool> DeleteAsync(int id);

        Task<IEnumerable<CampaignDto>> SearchAsync(string? q = null, DateTime? from = null, DateTime? to = null, decimal? minGoal = null, bool onlyActive = true);

        Task<decimal> GetCollectedAmountAsync(int campaignId);
        Task<int> GetDonationCountAsync(int campaignId);

        Task<IEnumerable<CampaignDto>> GetTopCampaignsByCollectedAmountAsync(int topN = 5);
    }
}
