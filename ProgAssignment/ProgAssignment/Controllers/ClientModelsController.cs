using Microsoft.AspNetCore.Mvc;
using ProgAssignment.Models;
using ProgAssignment.Services;

namespace ProgAssignment.Controllers
{
    public class ClientModelsController : Controller
    {
        private readonly ApiService _api;

        public ClientModelsController(ApiService api)
        {
            _api = api;
        }

        // GET: ClientModels
        public async Task<IActionResult> Index()
        {
            return View(await _api.GetClientsAsync());
        }

        // GET: ClientModels/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var client = await _api.GetClientByIdAsync(id.Value);
            if (client == null) return NotFound();
            return View(client);
        }

        // GET: ClientModels/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: ClientModels/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ClientId,Name,ContactDetails,Region")] ClientModel clientModel)
        {
            if (ModelState.IsValid)
            {
                await _api.CreateClientAsync(clientModel);
                return RedirectToAction(nameof(Index));
            }
            return View(clientModel);
        }

        // GET: ClientModels/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var client = await _api.GetClientByIdAsync(id.Value);
            if (client == null) return NotFound();
            return View(client);
        }

        // POST: ClientModels/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ClientId,Name,ContactDetails,Region")] ClientModel clientModel)
        {
            if (id != clientModel.ClientId) return NotFound();

            if (ModelState.IsValid)
            {
                await _api.UpdateClientAsync(clientModel);
                return RedirectToAction(nameof(Index));
            }
            return View(clientModel);
        }

        // GET: ClientModels/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var client = await _api.GetClientByIdAsync(id.Value);
            if (client == null) return NotFound();
            return View(client);
        }

        // POST: ClientModels/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _api.DeleteClientAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
