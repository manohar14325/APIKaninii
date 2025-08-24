using APIKaninii.Data;
using APIKaninii.Models;
using APIKaninii.Repositories;
using Microsoft.EntityFrameworkCore;
using Xunit;
using System.Linq;
using System.Threading.Tasks;

namespace APIKaninii.Tests.Repositories
{
    public class CampaignRepositoryTests
    {
        private CharityDbContext GetDbContext()
        {
            var options = new DbContextOptionsBuilder<CharityDbContext>()
                .UseInMemoryDatabase(databaseName: System.Guid.NewGuid().ToString())
                .Options;

            return new CharityDbContext(options);
        }

        [Fact]
        public async Task GetByIdWithDetailsAsync_ShouldReturnCampaignWithDonationsAndBeneficiaries()
        {
            using var context = GetDbContext();
            var repo = new CampaignRepository(context);

            var donor = new Donor
            {
                Id = 1,
                FullName = "John Doe",
                Email = "john.doe@example.com" // ✅ required field
            };

            var campaign = new Campaign { Id = 1, Title = "Help School", CreatedByDonor = donor };
            var donation = new Donation { Id = 1, Campaign = campaign, Donor = donor, Amount = 100 };

            context.Donors.Add(donor);
            context.Campaigns.Add(campaign);
            context.Donations.Add(donation);
            await context.SaveChangesAsync();

            var result = await repo.GetByIdWithDetailsAsync(1);

            Assert.NotNull(result);
            Assert.Equal("Help School", result!.Title);
            Assert.Single(result.Donations);
        }

        [Fact]
        public async Task GetDonationCountAsync_ShouldReturnCorrectCount()
        {
            using var context = GetDbContext();
            var repo = new CampaignRepository(context);

            var donor = new Donor
            {
                Id = 1,
                FullName = "Donor",
                Email = "donor@test.com"   // required property
            };

            var campaign = new Campaign { Id = 2, Title = "Food Drive", CreatedByDonor = donor };
            var donations = new[]
            {
                new Donation { Id = 1, Campaign = campaign, Donor = donor, Amount = 50 },
                new Donation { Id = 2, Campaign = campaign, Donor = donor, Amount = 75 }
            };

            context.Donors.Add(donor);
            context.Campaigns.Add(campaign);
            context.Donations.AddRange(donations);
            await context.SaveChangesAsync();

            var count = await repo.GetDonationCountAsync(2);

            Assert.Equal(2, count);
        }
    }
}
