using APIKaninii.DTOs;
using APIKaninii.Models;
using APIKaninii.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace APIKaninii.Services
{
    public class CampaignService : ICampaignService
    {
        private readonly ICampaignRepository _campaignRepo;
        private readonly IDonationRepository _donationRepo;

        public CampaignService(ICampaignRepository campaignRepo, IDonationRepository donationRepo)
        {
            _campaignRepo = campaignRepo;
            _donationRepo = donationRepo;
        }

        public async Task<(IEnumerable<CampaignDto> Items, int TotalCount)> GetAllPagedAsync(int pageIndex = 0, int pageSize = 20)
        {
            var (campaigns, totalCount) = await _campaignRepo.GetPagedAsync(
                pageIndex,
                pageSize,
                orderBy: q => q.OrderByDescending(c => c.StartDate),
                includeProperties: "CreatedByDonor,Beneficiaries");

            var dtos = campaigns.Select(c => MapToDto(c)).ToList();
            return (dtos, totalCount);
        }

        public async Task<CampaignDto?> GetByIdAsync(int id)
        {
            var campaign = await _campaignRepo.GetByIdWithDetailsAsync(id);
            return campaign == null ? null : MapToDto(campaign);
        }

        public async Task<CampaignDto> CreateAsync(CampaignDto dto, int createdByDonorId)
        {
            var campaign = new Campaign
            {
                Title = dto.Title,
                Description = dto.Description,
                GoalAmount = dto.GoalAmount,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                CreatedByDonorId = createdByDonorId
            };

            await _campaignRepo.AddAsync(campaign);
            await _campaignRepo.SaveChangesAsync();

            return MapToDto(campaign);
        }

        public async Task<CampaignDto?> UpdateAsync(int id, CampaignDto dto)
        {
            var existing = await _campaignRepo.GetByIdAsync(id);
            if (existing == null) return null;

            existing.Title = dto.Title;
            existing.Description = dto.Description;
            existing.GoalAmount = dto.GoalAmount;
            existing.StartDate = dto.StartDate;
            existing.EndDate = dto.EndDate;

            _campaignRepo.Update(existing);
            await _campaignRepo.SaveChangesAsync();

            return MapToDto(existing);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var campaign = await _campaignRepo.GetByIdAsync(id);
            if (campaign == null) return false;

            _campaignRepo.Remove(campaign);
            await _campaignRepo.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<CampaignDto>> SearchAsync(string? q = null, DateTime? from = null, DateTime? to = null, decimal? minGoal = null, bool onlyActive = true)
        {
            var campaigns = await _campaignRepo.SearchAsync(q, from, to, minGoal, null, onlyActive);
            return campaigns.Select(MapToDto).ToList();
        }

        public async Task<decimal> GetCollectedAmountAsync(int campaignId)
        {
            return await _donationRepo.GetTotalDonationsAsync();
        }

        public async Task<int> GetDonationCountAsync(int campaignId)
        {
            return await _donationRepo.GetDonationCountAsync();
        }

        public async Task<IEnumerable<CampaignDto>> GetTopCampaignsByCollectedAmountAsync(int topN = 5)
        {
            var campaigns = await _campaignRepo.GetTopCampaignsByCollectedAmountAsync(topN);
            return campaigns.Select(MapToDto).ToList();
        }

        // Helper: Map Campaign → CampaignDto
        private CampaignDto MapToDto(Campaign c)
        {
            return new CampaignDto
            {
                Id = c.Id,
                Title = c.Title,
                Description = c.Description,
                GoalAmount = c.GoalAmount,
                CollectedAmount = c.Donations?.Sum(d => d.Amount) ?? 0,
                StartDate = c.StartDate,
                EndDate = c.EndDate ?? DateTime.MaxValue
            };
        }
    }
}