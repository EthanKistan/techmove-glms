using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ProgAssignment.Models;
using ProgAssignment.Services;

namespace ProgAssignment.Controllers
{
    public class ContractModelsController : Controller
    {
        private readonly ApiService _api;

        public ContractModelsController(ApiService api)
        {
            _api = api;
        }

        // GET: ContractModels
        public async Task<IActionResult> Index(DateTime? startDate, DateTime? endDate, ContractStatus? status)
        {
            var contracts = await _api.GetContractsAsync(status, startDate, endDate);
            return View(contracts);
        }

        // GET: ContractModels/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var contract = await _api.GetContractByIdAsync(id.Value);
            if (contract == null) return NotFound();
            return View(contract);
        }

        // GET: ContractModels/Create
        public async Task<IActionResult> Create()
        {
            var clients = await _api.GetClientsAsync();
            ViewData["ClientId"] = new SelectList(clients, "ClientId", "Name");
            ViewBag.StatusList = new SelectList(Enum.GetValues(typeof(ContractStatus)));
            ViewBag.ContractTypeList = new SelectList(Enum.GetValues(typeof(ContractType)));
            return View();
        }

        // POST: ContractModels/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("ContractId,ClientId,StartDate,EndDate,Status,ServiceLevel,ContractType")] ContractModel contractModel,
            IFormFile? pdfFile)
        {
            if (contractModel.EndDate <= contractModel.StartDate)
                ModelState.AddModelError("EndDate", "End date must be after start date.");

            if (pdfFile != null && pdfFile.Length > 0)
            {
                if (Path.GetExtension(pdfFile.FileName).ToLower() != ".pdf")
                    ModelState.AddModelError("FilePath", "Only PDF files are allowed.");
            }

            if (ModelState.IsValid)
            {
                if (pdfFile != null && pdfFile.Length > 0)
                {
                    var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
                    Directory.CreateDirectory(uploadsFolder);
                    var fileName = Guid.NewGuid().ToString() + ".pdf";
                    var filePath = Path.Combine(uploadsFolder, fileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await pdfFile.CopyToAsync(stream);
                    }
                    contractModel.FilePath = "/uploads/" + fileName;
                }

                await _api.CreateContractAsync(contractModel);
                return RedirectToAction(nameof(Index));
            }

            var clients = await _api.GetClientsAsync();
            ViewData["ClientId"] = new SelectList(clients, "ClientId", "Name", contractModel.ClientId);
            ViewBag.StatusList = new SelectList(Enum.GetValues(typeof(ContractStatus)));
            ViewBag.ContractTypeList = new SelectList(Enum.GetValues(typeof(ContractType)));
            return View(contractModel);
        }

        // GET: ContractModels/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var contract = await _api.GetContractByIdAsync(id.Value);
            if (contract == null) return NotFound();

            var clients = await _api.GetClientsAsync();
            ViewData["ClientId"] = new SelectList(clients, "ClientId", "Name", contract.ClientId);
            ViewBag.StatusList = new SelectList(Enum.GetValues(typeof(ContractStatus)));
            return View(contract);
        }

        // POST: ContractModels/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ContractId,ClientId,StartDate,EndDate,Status,ServiceLevel")] ContractModel contractModel)
        {
            if (id != contractModel.ContractId) return NotFound();

            if (ModelState.IsValid)
            {
                await _api.UpdateContractAsync(contractModel);
                return RedirectToAction(nameof(Index));
            }

            var clients = await _api.GetClientsAsync();
            ViewData["ClientId"] = new SelectList(clients, "ClientId", "Name", contractModel.ClientId);
            ViewBag.StatusList = new SelectList(Enum.GetValues(typeof(ContractStatus)));
            return View(contractModel);
        }

        // GET: ContractModels/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var contract = await _api.GetContractByIdAsync(id.Value);
            if (contract == null) return NotFound();
            return View(contract);
        }

        // POST: ContractModels/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _api.DeleteContractAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
