using ApiTask.Models;
using ApiTask.Repository.Defination;
using Microsoft.EntityFrameworkCore;

namespace ApiTask.Repository
{
    public class ClientRepository : IClientRepository
    {
        private readonly ApitaskdbContext _context;

        public ClientRepository(ApitaskdbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Client>> GetAllClientsAsync(string? name = null, string? gender = null, DateTime? dob = null, int pageNumber = 1, int pageSize = 10)
        {
            var query = _context.Clients.Include(c => c.Addresses).AsQueryable();

            if (!string.IsNullOrEmpty(name))
                query = query.Where(c => c.FirstName.Contains(name) || c.LastName.Contains(name));

            if (!string.IsNullOrEmpty(gender))
                query = query.Where(c => c.Gender == gender);

            if (dob.HasValue)
                query = query.Where(c => c.DateOfBirth == DateOnly.FromDateTime( (DateTime)dob));

            return await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }
        public async Task<Client?> GetClientByIdAsync(int id)
        {
            return await _context.Clients
                                 .Include(c => c.Addresses)
                                 .FirstOrDefaultAsync(c => c.ClientId == id);
        }

        public async Task<Client> AddClientAsync(Client client)
        {
            _context.Clients.Add(client);
            await _context.SaveChangesAsync();
            return client;
        }

        public async Task<bool> UpdateClientAsync(int id, Client updatedClient)
        {
            var existing = await _context.Clients
                                         .Include(c => c.Addresses)
                                         .FirstOrDefaultAsync(c => c.ClientId == id);

            if (existing == null)
                return false;

            existing.Title = updatedClient.Title;
            existing.FirstName = updatedClient.FirstName;
            existing.LastName = updatedClient.LastName;
            existing.Gender = updatedClient.Gender;
            existing.DateOfBirth = updatedClient.DateOfBirth;

            // Addresses update logic if needed (you can replace or merge)
            existing.Addresses = updatedClient.Addresses;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteClientAsync(int id)
        {
            var client = await _context.Clients.FindAsync(id);
            if (client == null)
                return false;

            _context.Clients.Remove(client);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}