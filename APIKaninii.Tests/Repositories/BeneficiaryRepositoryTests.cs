using APIKanini.Models;
using APIKaninii.Data;
using APIKaninii.Models;
using APIKaninii.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace APIKaninii.Tests.Repositories
{
    public class BeneficiaryRepositoryTests
    {
        private CharityDbContext GetDbContext()
        {
            var options = new DbContextOptionsBuilder<CharityDbContext>()
                .UseInMemoryDatabase(databaseName: System.Guid.NewGuid().ToString())
                .Options;

            return new CharityDbContext(options);
        }

        [Fact]
        public async Task GetActiveAsync_ShouldReturnOnlyActive()
        {
            using var context = GetDbContext();
            var repo = new BeneficiaryRepository(context);

            await repo.AddAsync(new Beneficiary { Id = 1, Name = "Active", IsActive = true, Type = "School" });
            await repo.AddAsync(new Beneficiary { Id = 2, Name = "Inactive", IsActive = false, Type = "Hospital" });
            await repo.SaveChangesAsync();

            var result = await repo.GetActiveAsync();

            Assert.Single(result);
            Assert.Equal("Active", result.First().Name);
        }

        [Fact]
        public async Task SearchAsync_ShouldReturnMatchingBeneficiaries()
        {
            using var context = GetDbContext();
            var repo = new BeneficiaryRepository(context);

            await repo.AddAsync(new Beneficiary { Id = 1, Name = "Hope Foundation", Type = "NGO", IsActive = true });
            await repo.AddAsync(new Beneficiary { Id = 2, Name = "Bright Future", Type = "School", IsActive = true });
            await repo.SaveChangesAsync();

            var result = await repo.SearchAsync("Hope");

            Assert.Single(result);
            Assert.Equal("Hope Foundation", result.First().Name);
        }
    }
}
