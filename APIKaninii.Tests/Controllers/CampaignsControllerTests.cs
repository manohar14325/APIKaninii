using APIKaninii.Controllers;
using APIKaninii.DTOs;
using APIKaninii.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace APIKaninii.Tests.Controllers
{
    public class CampaignsControllerTests
    {
        private readonly Mock<ICampaignService> _serviceMock;
        private readonly CampaignsController _controller;

        public CampaignsControllerTests()
        {
            _serviceMock = new Mock<ICampaignService>();
            _controller = new CampaignsController(_serviceMock.Object);
        }

        
  
        [Fact]
        public async Task GetById_ShouldReturnOk_WhenCampaignExists()
        {
            var campaign = new CampaignDto { Id = 1, Title = "Flood Relief" };
            _serviceMock.Setup(s => s.GetByIdAsync(1)).ReturnsAsync(campaign);

            var result = await _controller.GetById(1);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CampaignDto>(okResult.Value);
            Assert.Equal("Flood Relief", returnValue.Title);
        }

        [Fact]
        public async Task GetById_ShouldReturnNotFound_WhenNotExists()
        {
            _serviceMock.Setup(s => s.GetByIdAsync(99)).ReturnsAsync((CampaignDto?)null);

            var result = await _controller.GetById(99);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task Create_ShouldReturnCreatedAtAction()
        {
            var campaign = new CampaignDto { Id = 1, Title = "New Campaign" };
            _serviceMock.Setup(s => s.CreateAsync(It.IsAny<CampaignDto>(), It.IsAny<int>()))
                        .ReturnsAsync(campaign);

            var result = await _controller.Create(campaign);

            var createdAt = Assert.IsType<CreatedAtActionResult>(result);
            var returnValue = Assert.IsType<CampaignDto>(createdAt.Value);
            Assert.Equal(1, returnValue.Id);
        }

        [Fact]
        public async Task Update_ShouldReturnOk_WhenUpdated()
        {
            var campaign = new CampaignDto { Id = 1, Title = "Updated Campaign" };
            _serviceMock.Setup(s => s.UpdateAsync(1, campaign)).ReturnsAsync(campaign);

            var result = await _controller.Update(1, campaign);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<CampaignDto>(okResult.Value);
            Assert.Equal("Updated Campaign", returnValue.Title);
        }

        [Fact]
        public async Task Update_ShouldReturnNotFound_WhenNotExists()
        {
            var campaign = new CampaignDto { Id = 99, Title = "Does Not Exist" };
            _serviceMock.Setup(s => s.UpdateAsync(99, campaign)).ReturnsAsync((CampaignDto?)null);

            var result = await _controller.Update(99, campaign);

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
