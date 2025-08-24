using APIKaninii.DTOs;
using APIKaninii.Models;
using APIKaninii.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace APIKaninii.Services
{
    public class DonationService : IDonationService
    {
        private readonly IDonationRepository _donationRepo;
        private readonly IGenericRepository<Donor> _donorRepo;
        private readonly IGenericRepository<Campaign> _campaignRepo;

        public DonationService(
            IDonationRepository donationRepo,
            IGenericRepository<Donor> donorRepo,
            IGenericRepository<Campaign> campaignRepo)
        {
            _donationRepo = donationRepo;
            _donorRepo = donorRepo;
            _campaignRepo = campaignRepo;
        }

        public async Task<DonationDto> CreateAsync(int donorId, int campaignId, decimal amount, DonationMode mode = DonationMode.Online, bool isAnonymous = false, string? note = null)
        {
            var donor = await _donorRepo.GetByIdAsync(donorId);
            var campaign = await _campaignRepo.GetByIdAsync(campaignId);

            if (donor == null || campaign == null)
                throw new ArgumentException("Invalid donor or campaign.");

            var donation = new Donation
            {
                DonorId = donorId,
                CampaignId = campaignId,
                Amount = amount,
                Mode = mode,
                IsAnonymous = isAnonymous,
                Note = note,
                DonatedAt = DateTime.UtcNow
            };

            await _donationRepo.AddAsync(donation);
            await _donationRepo.SaveChangesAsync();

            return new DonationDto
            {
                Id = donation.Id,
                Amount = donation.Amount,
                DonationDate = donation.DonatedAt,
                DonorName = isAnonymous ? "Anonymous" : donor.FullName,
                CampaignTitle = campaign.Title
            };
        }

        public async Task<IEnumerable<DonationDto>> GetByCampaignIdAsync(int campaignId)
        {
            var donations = await _donationRepo.GetByCampaignIdAsync(campaignId);
            return donations.Select(d => new DonationDto
            {
                Id = d.Id,
                Amount = d.Amount,
                DonationDate = d.DonatedAt,
                DonorName = d.IsAnonymous ? "Anonymous" : d.Donor.FullName,
                CampaignTitle = d.Campaign.Title
            }).ToList();
        }

        public async Task<IEnumerable<DonationDto>> GetByDonorIdAsync(int donorId)
        {
            var donations = await _donationRepo.GetByDonorIdAsync(donorId);
            return donations.Select(d => new DonationDto
            {
                Id = d.Id,
                Amount = d.Amount,
                DonationDate = d.DonatedAt,
                DonorName = d.IsAnonymous ? "Anonymous" : d.Donor.FullName,
                CampaignTitle = d.Campaign.Title
            }).ToList();
        }

        public async Task<decimal> GetTotalDonationsAsync()
        {
            return await _donationRepo.GetTotalDonationsAsync();
        }

        public async Task<int> GetDonationCountAsync()
        {
            return await _donationRepo.GetDonationCountAsync();
        }
    }
}