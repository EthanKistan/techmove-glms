using ProgAssignment.Models;

namespace ProgAssignment.API.Repositories
{
    public interface IContractRepository
    {
        Task<List<ContractModel>> GetAllAsync(ContractStatus? status, DateTime? startDate, DateTime? endDate);
        Task<ContractModel?> GetByIdAsync(int id);
        Task<ContractModel> CreateAsync(ContractModel contract);
        Task<bool> UpdateStatusAsync(int id, ContractStatus newStatus);
        Task AddCostAsync(int contractId, decimal amount);
        Task<bool> DeleteAsync(int id);
    }
}
