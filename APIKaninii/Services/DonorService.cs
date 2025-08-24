// File: Services/DonorService.cs
using APIKaninii.DTOs;
using APIKaninii.Models;
using APIKaninii.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace APIKaninii.Services
{
    public class DonorService : IDonorService
    {
        private readonly IDonorRepository _donorRepo;
        private readonly IGenericRepository<Donor> _genericDonorRepo;
        private readonly IGenericRepository<Campaign> _campaignRepo;

        public DonorService(
            IDonorRepository donorRepo,
            IGenericRepository<Donor> genericDonorRepo,
            IGenericRepository<Campaign> campaignRepo)
        {
            _donorRepo = donorRepo;
            _genericDonorRepo = genericDonorRepo;
            _campaignRepo = campaignRepo;
        }

        public async Task<UserDto> RegisterAsync(RegisterDto dto)
        {
            var existing = await _donorRepo.GetByEmailAsync(dto.Email);
            if (existing != null)
                throw new InvalidOperationException("Email already registered.");

            var donor = new Donor
            {
                FullName = dto.UserName,
                Email = dto.Email,
                Phone = null,
                IsVerified = false,
                CreatedAt = DateTime.UtcNow
            };

            await _genericDonorRepo.AddAsync(donor);
            await _genericDonorRepo.SaveChangesAsync();

            return new UserDto
            {
                Id = donor.Id,
                UserName = donor.FullName,
                Email = donor.Email,
                Role = "Donor" // Always "Donor" on register
            };
        }

        public async Task<TokenResponseDto> AuthenticateAsync(LoginDto dto)
        {
            var donor = await _donorRepo.GetByEmailAsync(dto.Email);
            if (donor == null || dto.Password != "password123")
                throw new UnauthorizedAccessException("Invalid credentials.");

            // Determine role: only admin@kaninii.org is Admin
            string role = "Donor";
            if (donor.Email.ToLower() == "admin@kaninii.org")
                role = "Admin";

            // Generate JWT token
            var token = GenerateJwtToken(donor.Id, donor.FullName, role);

            return new TokenResponseDto
            {
                Token = token,
                Expiration = DateTime.UtcNow.AddHours(2),
                UserName = donor.FullName,
                Role = role
            };
        }

        private string GenerateJwtToken(int id, string fullName, string role)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("your-very-secret-key-32-chars-min!"));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim("id", id.ToString()),
                new Claim(ClaimTypes.Name, fullName),
                new Claim(ClaimTypes.Role, role)
            };

            var token = new JwtSecurityToken(
                issuer: null,
                audience: null,
                claims: claims,
                expires: DateTime.UtcNow.AddHours(2),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public async Task<UserDto?> GetByIdAsync(int id)
        {
            var donor = await _donorRepo.GetByIdAsync(id);
            if (donor == null) return null;

            return new UserDto
            {
                Id = donor.Id,
                UserName = donor.FullName,
                Email = donor.Email,
                Role = "Donor"
            };
        }

        public async Task<IEnumerable<UserDto>> SearchAsync(string? q = null)
        {
            var donors = await _donorRepo.SearchAsync(q);
            return donors.Select(d => new UserDto
            {
                Id = d.Id,
                UserName = d.FullName,
                Email = d.Email,
                Role = "Donor"
            }).ToList();
        }

        public async Task<decimal> GetTotalDonatedAsync(int donorId)
        {
            return await _donorRepo.GetTotalDonatedAsync(donorId);
        }

        public async Task<int> GetDonationCountAsync(int donorId)
        {
            return await _donorRepo.GetDonationCountAsync(donorId);
        }

        public async Task<IEnumerable<UserDto>> GetTopDonorsAsync(int topN = 10)
        {
            var topDonors = await _donorRepo.GetTopDonorsAsync(topN);
            return topDonors.Select(t => new UserDto
            {
                Id = t.Donor.Id,
                UserName = t.Donor.FullName,
                Email = t.Donor.Email,
                Role = "Donor"
            }).ToList();
        }
    }
}