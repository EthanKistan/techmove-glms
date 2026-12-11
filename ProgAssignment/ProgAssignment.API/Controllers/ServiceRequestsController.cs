using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProgAssignment.API.Repositories;
using ProgAssignment.API.Services;
using ProgAssignment.Models;

namespace ProgAssignment.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ServiceRequestsController : ControllerBase
    {
        private readonly IServiceRequestRepository _repo;
        private readonly IContractService _service;

        public ServiceRequestsController(IServiceRequestRepository repo, IContractService service)
        {
            _repo = repo;
            _service = service;
        }

        // GET /api/servicerequests
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] int? contractId)
        {
            var requests = await _repo.GetAllAsync(contractId);
            return Ok(requests);
        }

        // GET /api/servicerequests/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var request = await _repo.GetByIdAsync(id);
            if (request == null) return NotFound();
            return Ok(request);
        }

        // POST /api/servicerequests
        // Uses the State pattern (via ContractService) to validate the contract status
        // before allowing a service request to be created.
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ServiceRequestModel request)
        {
            var (success, error, created) = await _service.CreateServiceRequestAsync(request);
            if (!success) return BadRequest(new { message = error });
            return CreatedAtAction(nameof(GetById), new { id = created!.ServiceRequestId }, created);
        }

        // PUT /api/servicerequests/{id}
        // If the status is being changed to Approved for the first time,
        // the service request cost is added to the parent contract's BaseCost.
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] ServiceRequestModel request)
        {
            request.ServiceRequestId = id;

            // Check previous status before updating
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return NotFound();

            bool wasNotApproved = existing.Status != ServiceRequestStatus.Approved;
            bool isNowApproved  = request.Status == ServiceRequestStatus.Approved;

            var success = await _repo.UpdateAsync(request);
            if (!success) return NotFound();

            // Roll cost up to the contract only when transitioning INTO Approved
            if (wasNotApproved && isNowApproved && request.Cost.HasValue)
                await _service.AddApprovedCostToContractAsync(request.ContractId, request.Cost.Value);

            return Ok(request);
        }

        // DELETE /api/servicerequests/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _repo.DeleteAsync(id);
            if (!success) return NotFound();
            return NoContent();
        }
    }
}
