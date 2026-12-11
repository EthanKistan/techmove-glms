using Microsoft.EntityFrameworkCore;
using ProgAssignment.Models;

namespace ProgAssignment.API.Repositories
{
    public class ClientRepository : IClientRepository
    {
        private readonly AppDbContext _db;

        public ClientRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<List<ClientModel>> GetAllAsync()
        {
            return await _db.Clients.ToListAsync();
        }

        public async Task<ClientModel?> GetByIdAsync(int id)
        {
            return await _db.Clients.FindAsync(id);
        }

        public async Task<ClientModel> CreateAsync(ClientModel client)
        {
            _db.Clients.Add(client);
            await _db.SaveChangesAsync();
            return client;
        }

        public async Task<bool> UpdateAsync(ClientModel client)
        {
            var existing = await _db.Clients.FindAsync(client.ClientId);
            if (existing == null) return false;

            existing.Name = client.Name;
            existing.ContactDetails = client.ContactDetails;
            existing.Region = client.Region;

            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var client = await _db.Clients.FindAsync(id);
            if (client == null) return false;

            _db.Clients.Remove(client);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
