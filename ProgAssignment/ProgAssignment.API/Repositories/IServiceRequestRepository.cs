using ProgAssignment.Models;

namespace ProgAssignment.API.Repositories
{
    public interface IServiceRequestRepository
    {
        Task<List<ServiceRequestModel>> GetAllAsync(int? contractId);
        Task<ServiceRequestModel?> GetByIdAsync(int id);
        Task<ServiceRequestModel> CreateAsync(ServiceRequestModel request);
        Task<bool> UpdateAsync(ServiceRequestModel request);
        Task<bool> DeleteAsync(int id);
    }
}
