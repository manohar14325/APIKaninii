// File: Controllers/CampaignsController.cs
using APIKaninii.DTOs;
using APIKaninii.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace APIKaninii.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CampaignsController : ControllerBase
    {
        private readonly ICampaignService _campaignService;

        public CampaignsController(ICampaignService campaignService)
        {
            _campaignService = campaignService;
        }

        // GET: api/campaigns
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] int page = 0, [FromQuery] int size = 20)
        {
            var (items, total) = await _campaignService.GetAllPagedAsync(page, size);
            return Ok(new { items, total });
        }

        // GET: api/campaigns/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var dto = await _campaignService.GetByIdAsync(id);
            if (dto == null)
                return NotFound();
            return Ok(dto);
        }

        // POST: api/campaigns
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] CampaignDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // In real app: get donorId from JWT token
            int createdByDonorId = 1; // Temp: Asha Verma (from seed)

            var result = await _campaignService.CreateAsync(dto, createdByDonorId);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        // PUT: api/campaigns/5
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, [FromBody] CampaignDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _campaignService.UpdateAsync(id, dto);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        // DELETE: api/campaigns/5
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _campaignService.DeleteAsync(id);
            if (!success)
                return NotFound();
            return NoContent();
        }

        // GET: api/campaigns/search?q=flood
        [HttpGet("search")]
        public async Task<IActionResult> Search(
            [FromQuery] string? q = null,
            [FromQuery] DateTime? from = null,
            [FromQuery] DateTime? to = null,
            [FromQuery] decimal? minGoal = null)
        {
            var results = await _campaignService.SearchAsync(q, from, to, minGoal);
            return Ok(results);
        }
    }
}