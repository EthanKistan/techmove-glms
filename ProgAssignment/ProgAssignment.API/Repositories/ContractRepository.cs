using Microsoft.EntityFrameworkCore;
using ProgAssignment.Models;

namespace ProgAssignment.API.Repositories
{
    public class ContractRepository : IContractRepository
    {
        private readonly AppDbContext _db;

        public ContractRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<List<ContractModel>> GetAllAsync(
            ContractStatus? status, DateTime? startDate, DateTime? endDate)
        {
            var query = _db.Contracts.Include(c => c.ClientModel).AsQueryable();

            if (status.HasValue)
                query = query.Where(c => c.Status == status.Value);
            if (startDate.HasValue)
                query = query.Where(c => c.StartDate >= startDate.Value);
            if (endDate.HasValue)
                query = query.Where(c => c.EndDate <= endDate.Value);

            return await query.ToListAsync();
        }

        public async Task<ContractModel?> GetByIdAsync(int id)
        {
            return await _db.Contracts
                .Include(c => c.ClientModel)
                .Include(c => c.ServiceRequests)
                .FirstOrDefaultAsync(c => c.ContractId == id);
        }

        public async Task<ContractModel> CreateAsync(ContractModel contract)
        {
            _db.Contracts.Add(contract);
            await _db.SaveChangesAsync();
            return contract;
        }

        public async Task<bool> UpdateStatusAsync(int id, ContractStatus newStatus)
        {
            var contract = await _db.Contracts.FindAsync(id);
            if (contract == null) return false;

            contract.Status = newStatus;
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task AddCostAsync(int contractId, decimal amount)
        {
            var contract = await _db.Contracts.FindAsync(contractId);
            if (contract != null)
            {
                contract.BaseCost += amount;
                await _db.SaveChangesAsync();
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var contract = await _db.Contracts.FindAsync(id);
            if (contract == null) return false;

            _db.Contracts.Remove(contract);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
