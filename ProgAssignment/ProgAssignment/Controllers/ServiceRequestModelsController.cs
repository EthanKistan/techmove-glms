using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ProgAssignment.Models;
using ProgAssignment.Services;

namespace ProgAssignment.Controllers
{
    public class ServiceRequestModelsController : Controller
    {
        private readonly ApiService _api;
        private readonly IConfiguration _configuration;

        public ServiceRequestModelsController(ApiService api, IConfiguration configuration)
        {
            _api = api;
            _configuration = configuration;
        }

        // GET: ServiceRequestModels
        public async Task<IActionResult> Index()
        {
            return View(await _api.GetServiceRequestsAsync());
        }

        // GET: ServiceRequestModels/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var request = await _api.GetServiceRequestByIdAsync(id.Value);
            if (request == null) return NotFound();
            return View(request);
        }

        // GET: ServiceRequestModels/Create
        public async Task<IActionResult> Create()
        {
            ViewBag.UsdToZar = await GetUsdToZarRate();
            var contracts = await _api.GetContractsAsync();
            ViewData["ContractId"] = new SelectList(contracts, "ContractId", "ContractId");
            return View();
        }

        // POST: ServiceRequestModels/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ServiceRequestId,ContractId,Description,Cost")] ServiceRequestModel serviceRequestModel)
        {
            serviceRequestModel.Status = ServiceRequestStatus.Pending;

            var (success, error, _) = await _api.CreateServiceRequestAsync(serviceRequestModel);

            if (!success)
            {
                ModelState.AddModelError("", error);
                ViewBag.UsdToZar = await GetUsdToZarRate();
                var contracts = await _api.GetContractsAsync();
                ViewData["ContractId"] = new SelectList(contracts, "ContractId", "ContractId", serviceRequestModel.ContractId);
                return View(serviceRequestModel);
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: ServiceRequestModels/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var request = await _api.GetServiceRequestByIdAsync(id.Value);
            if (request == null) return NotFound();

            var contracts = await _api.GetContractsAsync();
            ViewData["ContractId"] = new SelectList(contracts, "ContractId", "ContractId", request.ContractId);
            ViewBag.StatusList = new SelectList(Enum.GetValues(typeof(ServiceRequestStatus)));
            return View(request);
        }

        // POST: ServiceRequestModels/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ServiceRequestId,ContractId,Description,Cost,Status")] ServiceRequestModel serviceRequestModel)
        {
            if (id != serviceRequestModel.ServiceRequestId) return NotFound();

            if (ModelState.IsValid)
            {
                await _api.UpdateServiceRequestAsync(serviceRequestModel);
                return RedirectToAction(nameof(Index));
            }

            var contracts = await _api.GetContractsAsync();
            ViewData["ContractId"] = new SelectList(contracts, "ContractId", "ContractId", serviceRequestModel.ContractId);
            ViewBag.StatusList = new SelectList(Enum.GetValues(typeof(ServiceRequestStatus)));
            return View(serviceRequestModel);
        }

        // GET: ServiceRequestModels/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var request = await _api.GetServiceRequestByIdAsync(id.Value);
            if (request == null) return NotFound();
            return View(request);
        }

        // POST: ServiceRequestModels/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _api.DeleteServiceRequestAsync(id);
            return RedirectToAction(nameof(Index));
        }

        private async Task<decimal> GetUsdToZarRate()
        {
            try
            {
                var apiKey = _configuration["ExchangeRateApi:ApiKey"];
                using var client = new HttpClient();
                var response = await client.GetStringAsync($"https://v6.exchangerate-api.com/v6/{apiKey}/latest/USD");
                var json = System.Text.Json.JsonDocument.Parse(response);
                return json.RootElement.GetProperty("conversion_rates").GetProperty("ZAR").GetDecimal();
            }
            catch
            {
                return 18.5m; // fallback rate
            }
        }
    }
}
