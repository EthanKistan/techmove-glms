using Microsoft.EntityFrameworkCore;
using ProgAssignment.Models;

namespace ProgAssignment.API.Repositories
{
    public class ServiceRequestRepository : IServiceRequestRepository
    {
        private readonly AppDbContext _db;

        public ServiceRequestRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<List<ServiceRequestModel>> GetAllAsync(int? contractId)
        {
            var query = _db.ServiceRequests.AsQueryable();

            if (contractId.HasValue)
                query = query.Where(s => s.ContractId == contractId.Value);

            return await query.ToListAsync();
        }

        public async Task<ServiceRequestModel?> GetByIdAsync(int id)
        {
            return await _db.ServiceRequests.FindAsync(id);
        }

        public async Task<ServiceRequestModel> CreateAsync(ServiceRequestModel request)
        {
            _db.ServiceRequests.Add(request);
            await _db.SaveChangesAsync();
            return request;
        }

        public async Task<bool> UpdateAsync(ServiceRequestModel request)
        {
            var existing = await _db.ServiceRequests.FindAsync(request.ServiceRequestId);
            if (existing == null) return false;

            existing.Description = request.Description;
            existing.Cost = request.Cost;
            existing.Status = request.Status;

            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var request = await _db.ServiceRequests.FindAsync(id);
            if (request == null) return false;

            _db.ServiceRequests.Remove(request);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
