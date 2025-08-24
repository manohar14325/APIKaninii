using APIKaninii.Data;
using APIKaninii.Models;
using APIKaninii.Repositories;
using Microsoft.EntityFrameworkCore;
using Xunit;
using System.Linq;
using System.Threading.Tasks;

namespace APIKaninii.Tests.Repositories
{
    public class DonorRepositoryTests
    {
        private CharityDbContext GetDbContext()
        {
            var options = new DbContextOptionsBuilder<CharityDbContext>()
                .UseInMemoryDatabase(databaseName: System.Guid.NewGuid().ToString())
                .Options;

            return new CharityDbContext(options);
        }

        [Fact]
        public async Task GetByEmailAsync_ShouldReturnCorrectDonor()
        {
            using var context = GetDbContext();
            var repo = new DonorRepository(context);

            await repo.AddAsync(new Donor { Id = 1, FullName = "John Doe", Email = "john@example.com" });
            await repo.SaveChangesAsync();

            var donor = await repo.GetByEmailAsync("john@example.com");

            Assert.NotNull(donor);
            Assert.Equal("John Doe", donor!.FullName);
        }

        [Fact]
        public async Task GetTotalDonatedAsync_ShouldReturnCorrectAmount()
        {
            using var context = GetDbContext();
            var repo = new DonorRepository(context);

            var donor = new Donor
            {
                Id = 1,
                FullName = "Test Donor",
                Email = "donor@test.com",   // required
                // if required
            };

            var donations = new[]
            {
                new Donation { Id = 1, Donor = donor, Amount = 50 },
                new Donation { Id = 2, Donor = donor, Amount = 100 }
            };

            context.Donors.Add(donor);
            context.Donations.AddRange(donations);
            await context.SaveChangesAsync();

            var total = await repo.GetTotalDonatedAsync(1);

            Assert.Equal(150, total);
        }
    }
}
