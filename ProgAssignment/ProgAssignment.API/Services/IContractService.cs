using ProgAssignment.Models;

namespace ProgAssignment.API.Services
{
    public interface IContractService
    {
        Task<List<ContractModel>> GetContractsAsync(ContractStatus? status, DateTime? startDate, DateTime? endDate);
        Task<ContractModel?> GetContractByIdAsync(int id);
        Task<ContractModel> CreateContractAsync(ContractModel contract);
        Task<bool> UpdateContractStatusAsync(int id, ContractStatus newStatus);
        Task<bool> DeleteContractAsync(int id);
        Task<(bool success, string error, ServiceRequestModel? result)> CreateServiceRequestAsync(ServiceRequestModel request);
        Task AddApprovedCostToContractAsync(int contractId, decimal amount);
    }
}
