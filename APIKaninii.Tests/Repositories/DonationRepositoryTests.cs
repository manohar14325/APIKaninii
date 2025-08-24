using APIKaninii.Data;
using APIKaninii.Models;
using APIKaninii.Repositories;
using Microsoft.EntityFrameworkCore;
using Xunit;
using System.Linq;
using System.Threading.Tasks;

namespace APIKaninii.Tests.Repositories
{
    public class DonationRepositoryTests
    {
        private CharityDbContext GetDbContext()
        {
            var options = new DbContextOptionsBuilder<CharityDbContext>()
                .UseInMemoryDatabase(databaseName: System.Guid.NewGuid().ToString())
                .Options;

            return new CharityDbContext(options);
        }

        [Fact]
        public async Task GetByCampaignIdAsync_ShouldReturnDonationsForCampaign()
        {
            using var context = GetDbContext();
            var repo = new DonationRepository(context);

            var donor = new Donor
            {
                Id = 1,
                FullName = "Donor",
                Email = "donor@test.com"   // required property
            };

            var campaign = new Campaign { Id = 1, Title = "Charity Campaign", CreatedByDonor = donor };
            var donation = new Donation { Id = 1, Campaign = campaign, Donor = donor, Amount = 200 };

            context.Donors.Add(donor);
            context.Campaigns.Add(campaign);
            context.Donations.Add(donation);
            await context.SaveChangesAsync();

            var result = await repo.GetByCampaignIdAsync(1);

            Assert.Single(result);
            Assert.Equal(200, result.First().Amount);
        }

        [Fact]
        public async Task GetTotalDonationsAsync_ShouldReturnSumOfAll()
        {
            using var context = GetDbContext();
            var repo = new DonationRepository(context);

            context.Donations.AddRange(
                new Donation { Id = 1, Amount = 100 },
                new Donation { Id = 2, Amount = 150 }
            );
            await context.SaveChangesAsync();

            var total = await repo.GetTotalDonationsAsync();

            Assert.Equal(250, total);
        }
    }
}
