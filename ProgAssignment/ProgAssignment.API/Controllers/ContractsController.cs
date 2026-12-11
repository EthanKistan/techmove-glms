using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProgAssignment.API.Services;
using ProgAssignment.Models;

namespace ProgAssignment.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ContractsController : ControllerBase
    {
        private readonly IContractService _service;

        public ContractsController(IContractService service)
        {
            _service = service;
        }

        // GET /api/contracts
        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] ContractStatus? status,
            [FromQuery] DateTime? startDate,
            [FromQuery] DateTime? endDate)
        {
            var contracts = await _service.GetContractsAsync(status, startDate, endDate);
            return Ok(contracts);
        }

        // GET /api/contracts/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var contract = await _service.GetContractByIdAsync(id);
            if (contract == null) return NotFound();
            return Ok(contract);
        }

        // POST /api/contracts
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ContractModel contract)
        {
            var created = await _service.CreateContractAsync(contract);
            return CreatedAtAction(nameof(GetById), new { id = created.ContractId }, created);
        }

        // PATCH /api/contracts/{id}/status
        [HttpPatch("{id}/status")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateStatusRequest request)
        {
            var success = await _service.UpdateContractStatusAsync(id, request.Status);
            if (!success) return NotFound();
            return Ok(new { message = "Status updated." });
        }

        // DELETE /api/contracts/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _service.DeleteContractAsync(id);
            if (!success) return NotFound();
            return NoContent();
        }
    }

    public class UpdateStatusRequest
    {
        public ContractStatus Status { get; set; }
    }
}
