using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProgAssignment.API.Repositories;
using ProgAssignment.Models;

namespace ProgAssignment.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ClientsController : ControllerBase
    {
        private readonly IClientRepository _repo;

        public ClientsController(IClientRepository repo)
        {
            _repo = repo;
        }

        // GET /api/clients
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var clients = await _repo.GetAllAsync();
            return Ok(clients);
        }

        // GET /api/clients/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var client = await _repo.GetByIdAsync(id);
            if (client == null) return NotFound();
            return Ok(client);
        }

        // POST /api/clients
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ClientModel client)
        {
            var created = await _repo.CreateAsync(client);
            return CreatedAtAction(nameof(GetById), new { id = created.ClientId }, created);
        }

        // PUT /api/clients/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] ClientModel client)
        {
            client.ClientId = id;
            var success = await _repo.UpdateAsync(client);
            if (!success) return NotFound();
            return Ok(client);
        }

        // DELETE /api/clients/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _repo.DeleteAsync(id);
            if (!success) return NotFound();
            return NoContent();
        }
    }
}
