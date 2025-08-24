using APIKanini.Models;
using APIKaninii.Controllers;
using APIKaninii.Models;
using APIKaninii.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace APIKaninii.Tests.Controllers
{
    public class BeneficiariesControllerTests
    {
        private readonly Mock<IBeneficiaryService> _serviceMock;
        private readonly BeneficiariesController _controller;

        public BeneficiariesControllerTests()
        {
            _serviceMock = new Mock<IBeneficiaryService>();
            _controller = new BeneficiariesController(_serviceMock.Object);
        }

        [Fact]
        public async Task GetAll_ShouldReturnOkWithBeneficiaries()
        {
            // Arrange
            var beneficiaries = new List<Beneficiary>
            {
                new Beneficiary { Id = 1, Name = "NGO 1" },
                new Beneficiary { Id = 2, Name = "NGO 2" }
            };
            _serviceMock.Setup(s => s.GetActiveAsync()).ReturnsAsync(beneficiaries);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsAssignableFrom<IEnumerable<Beneficiary>>(okResult.Value);
            Assert.Equal(2, ((List<Beneficiary>)returnValue).Count);
        }

        [Fact]
        public async Task GetById_ShouldReturnOk_WhenBeneficiaryExists()
        {
            // Arrange
            var beneficiary = new Beneficiary { Id = 1, Name = "NGO 1" };
            _serviceMock.Setup(s => s.GetByIdAsync(1)).ReturnsAsync(beneficiary);

            // Act
            var result = await _controller.GetById(1);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<Beneficiary>(okResult.Value);
            Assert.Equal(1, returnValue.Id);
        }

        [Fact]
        public async Task GetById_ShouldReturnNotFound_WhenBeneficiaryDoesNotExist()
        {
            _serviceMock.Setup(s => s.GetByIdAsync(99)).ReturnsAsync((Beneficiary?)null);

            var result = await _controller.GetById(99);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task Search_ShouldReturnOkWithResults()
        {
            var beneficiaries = new List<Beneficiary>
            {
                new Beneficiary { Id = 1, Name = "NGO Search" }
            };
            _serviceMock.Setup(s => s.SearchAsync("NGO")).ReturnsAsync(beneficiaries);

            var result = await _controller.Search("NGO");

            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsAssignableFrom<IEnumerable<Beneficiary>>(okResult.Value);
            Assert.Single(returnValue);
        }

        [Fact]
        public async Task Create_ShouldReturnCreatedAtAction()
        {
            var beneficiary = new Beneficiary { Id = 1, Name = "New NGO" };
            _serviceMock.Setup(s => s.CreateAsync(It.IsAny<Beneficiary>())).ReturnsAsync(beneficiary);

            var result = await _controller.Create(beneficiary);

            var createdAt = Assert.IsType<CreatedAtActionResult>(result);
            var returnValue = Assert.IsType<Beneficiary>(createdAt.Value);
            Assert.Equal(1, returnValue.Id);
        }

        [Fact]
        public async Task Update_ShouldReturnOk_WhenUpdated()
        {
            var beneficiary = new Beneficiary { Id = 1, Name = "Updated NGO" };
            _serviceMock.Setup(s => s.UpdateAsync(1, beneficiary)).ReturnsAsync(beneficiary);

            var result = await _controller.Update(1, beneficiary);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<Beneficiary>(okResult.Value);
            Assert.Equal("Updated NGO", returnValue.Name);
        }

        [Fact]
        public async Task Update_ShouldReturnNotFound_WhenNotExists()
        {
            var beneficiary = new Beneficiary { Id = 1, Name = "NGO" };
            _serviceMock.Setup(s => s.UpdateAsync(1, beneficiary)).ReturnsAsync((Beneficiary?)null);

            var result = await _controller.Update(1, beneficiary);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task Delete_ShouldReturnNoContent_WhenDeleted()
        {
            _serviceMock.Setup(s => s.DeleteAsync(1)).ReturnsAsync(true);

            var result = await _controller.Delete(1);

            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task Delete_ShouldReturnNotFound_WhenNotExists()
        {
            _serviceMock.Setup(s => s.DeleteAsync(99)).ReturnsAsync(false);

            var result = await _controller.Delete(99);

            Assert.IsType<NotFoundResult>(result);
        }
    }
}
