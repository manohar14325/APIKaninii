// File: Controllers/DonorsController.cs
using APIKaninii.DTOs;
using APIKaninii.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace APIKaninii.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DonorsController : ControllerBase
    {
        private readonly IDonorService _donorService;

        public DonorsController(IDonorService donorService)
        {
            _donorService = donorService;
        }

        // Helper: Get current user ID from JWT token
        private int GetCurrentUserId()
        {
            var idClaim = User.FindFirst("id")?.Value;
            if (idClaim == null || !int.TryParse(idClaim, out int id))
                return 0;
            return id;
        }

        // GET: api/donors/1
        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> GetById(int id)
        {
            var currentId = GetCurrentUserId();
            if (id != currentId)
                return Forbid(); // Can't view others

            var dto = await _donorService.GetByIdAsync(id);
            if (dto == null)
                return NotFound();
            return Ok(dto);
        }

        // GET: api/donors/1/stats
        [HttpGet("{id}/stats")]
        [Authorize]
        public async Task<IActionResult> GetStats(int id)
        {
            var currentId = GetCurrentUserId();
            if (id != currentId)
                return Forbid();

            var total = await _donorService.GetTotalDonatedAsync(id);
            var count = await _donorService.GetDonationCountAsync(id);
            return Ok(new { TotalDonated = total, DonationCount = count });
        }

        // GET: api/donors/top
        [HttpGet("top")]
        public async Task<IActionResult> GetTopDonors([FromQuery] int top = 10)
        {
            var donors = await _donorService.GetTopDonorsAsync(top);
            return Ok(donors);
        }
    }
}