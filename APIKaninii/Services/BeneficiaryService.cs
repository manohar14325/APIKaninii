using APIKanini.Models;
using APIKaninii.Models;
using APIKaninii.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace APIKaninii.Services
{
    public class BeneficiaryService : IBeneficiaryService
    {
        private readonly IBeneficiaryRepository _beneficiaryRepo;

        public BeneficiaryService(IBeneficiaryRepository beneficiaryRepo)
        {
            _beneficiaryRepo = beneficiaryRepo;
        }

        public async Task<IEnumerable<Beneficiary>> GetActiveAsync()
        {
            return await _beneficiaryRepo.GetActiveAsync();
        }

        public async Task<IEnumerable<Beneficiary>> SearchAsync(string? q = null)
        {
            return await _beneficiaryRepo.SearchAsync(q);
        }

        public async Task<Beneficiary?> GetByIdAsync(int id)
        {
            return await _beneficiaryRepo.GetByIdAsync(id);
        }

        public async Task<Beneficiary> CreateAsync(Beneficiary beneficiary)
        {
            await _beneficiaryRepo.AddAsync(beneficiary);
            await _beneficiaryRepo.SaveChangesAsync();
            return beneficiary;
        }

        public async Task<Beneficiary?> UpdateAsync(int id, Beneficiary beneficiary)
        {
            var existing = await _beneficiaryRepo.GetByIdAsync(id);
            if (existing == null) return null;

            existing.Name = beneficiary.Name;
            existing.Type = beneficiary.Type;
            existing.ContactEmail = beneficiary.ContactEmail;
            existing.City = beneficiary.City;
            existing.IsActive = beneficiary.IsActive;

            _beneficiaryRepo.Update(existing);
            await _beneficiaryRepo.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var beneficiary = await _beneficiaryRepo.GetByIdAsync(id);
            if (beneficiary == null) return false;

            _beneficiaryRepo.Remove(beneficiary);
            await _beneficiaryRepo.SaveChangesAsync();
            return true;
        }

        public async Task<int> GetCampaignsCountAsync(int beneficiaryId)
        {
            return await _beneficiaryRepo.GetCampaignsCountAsync(beneficiaryId);
        }
    }
}