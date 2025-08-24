using APIKanini.Models;
using APIKaninii.Models;
using APIKaninii.Repositories;
using APIKaninii.Services;
using FluentAssertions;
using Moq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace APIKaninii.Tests.Services
{
    public class BeneficiaryServiceTests
    {
        private readonly Mock<IBeneficiaryRepository> _mockRepo;
        private readonly BeneficiaryService _service;

        public BeneficiaryServiceTests()
        {
            _mockRepo = new Mock<IBeneficiaryRepository>();
            _service = new BeneficiaryService(_mockRepo.Object);
        }

        [Fact]
        public async Task GetActiveAsync_ShouldReturnActiveBeneficiaries()
        {
            // Arrange
            var beneficiaries = new List<Beneficiary>
            {
                new Beneficiary { Id = 1, Name = "Active1", IsActive = true }
            };
            _mockRepo.Setup(r => r.GetActiveAsync()).ReturnsAsync(beneficiaries);

            // Act
            var result = await _service.GetActiveAsync();

            // Assert
            result.Should().HaveCount(1);
            result.Should().ContainSingle(b => b.Name == "Active1");
        }

        [Fact]
        public async Task CreateAsync_ShouldAddAndReturnBeneficiary()
        {
            var beneficiary = new Beneficiary { Id = 1, Name = "New Beneficiary" };

            _mockRepo.Setup(r => r.AddAsync(beneficiary)).Returns(Task.CompletedTask);
           

            var result = await _service.CreateAsync(beneficiary);

            result.Should().BeEquivalentTo(beneficiary);
            _mockRepo.Verify(r => r.AddAsync(beneficiary), Times.Once);
            _mockRepo.Verify(r => r.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task UpdateAsync_ShouldReturnNull_IfNotFound()
        {
            _mockRepo.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Beneficiary?)null);

            var result = await _service.UpdateAsync(99, new Beneficiary { Id = 99 });

            result.Should().BeNull();
        }

        [Fact]
        public async Task DeleteAsync_ShouldReturnTrue_WhenDeleted()
        {
            var beneficiary = new Beneficiary { Id = 1, Name = "Test" };
            _mockRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(beneficiary);

            var result = await _service.DeleteAsync(1);

            result.Should().BeTrue();
            _mockRepo.Verify(r => r.Remove(beneficiary), Times.Once);
            _mockRepo.Verify(r => r.SaveChangesAsync(), Times.Once);
        }
    }
}
