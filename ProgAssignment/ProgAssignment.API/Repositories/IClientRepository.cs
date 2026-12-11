using ProgAssignment.Models;

namespace ProgAssignment.API.Repositories
{
    public interface IClientRepository
    {
        Task<List<ClientModel>> GetAllAsync();
        Task<ClientModel?> GetByIdAsync(int id);
        Task<ClientModel> CreateAsync(ClientModel client);
        Task<bool> UpdateAsync(ClientModel client);
        Task<bool> DeleteAsync(int id);
    }
}
