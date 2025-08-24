// File: Controllers/DonationsController.cs
using APIKaninii.DTOs;
using APIKaninii.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace APIKaninii.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DonationsController : ControllerBase
    {
        private readonly IDonationService _donationService;

        public DonationsController(IDonationService donationService)
        {
            _donationService = donationService;
        }

        // POST: api/donations
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Donate(
            [FromForm] int donorId,
            [FromForm] int campaignId,
            [FromForm] decimal amount,
            [FromForm] bool isAnonymous = false,
            [FromForm] string? note = null)
        {
            try
            {
                var dto = await _donationService.CreateAsync(
                    donorId, campaignId, amount, isAnonymous: isAnonymous, note: note);

                return CreatedAtAction(nameof(GetByCampaign), new { campaignId }, dto);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // GET: api/donations/campaign/1
        [HttpGet("campaign/{campaignId}")]
        public async Task<IActionResult> GetByCampaign(int campaignId)
        {
            var donations = await _donationService.GetByCampaignIdAsync(campaignId);
            return Ok(donations);
        }

        // GET: api/donations/donor/1
        [HttpGet("donor/{donorId}")]
        [Authorize]
        public async Task<IActionResult> GetByDonor(int donorId)
        {
            var donations = await _donationService.GetByDonorIdAsync(donorId);
            return Ok(donations);
        }
    }
}