// File: Controllers/BeneficiariesController.cs
using APIKanini.Models;
using APIKaninii.Models;
using APIKaninii.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace APIKaninii.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BeneficiariesController : ControllerBase
    {
        private readonly IBeneficiaryService _beneficiaryService;

        public BeneficiariesController(IBeneficiaryService beneficiaryService)
        {
            _beneficiaryService = beneficiaryService;
        }

        // GET: api/beneficiaries
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var beneficiaries = await _beneficiaryService.GetActiveAsync();
            return Ok(beneficiaries);
        }

        // GET: api/beneficiaries/1
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var ben = await _beneficiaryService.GetByIdAsync(id);
            if (ben == null)
                return NotFound();
            return Ok(ben);
        }

        // GET: api/beneficiaries/search?q=NGO
        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string? q = null)
        {
            var results = await _beneficiaryService.SearchAsync(q);
            return Ok(results);
        }

        // POST: api/beneficiaries
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] Beneficiary beneficiary)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _beneficiaryService.CreateAsync(beneficiary);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        // PUT: api/beneficiaries/1
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, [FromBody] Beneficiary beneficiary)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _beneficiaryService.UpdateAsync(id, beneficiary);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        // DELETE: api/beneficiaries/1
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _beneficiaryService.DeleteAsync(id);
            if (!success)
                return NotFound();
            return NoContent();
        }
    }
}